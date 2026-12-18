// Home story helpers: browser storage, generated palettes, smooth section scrolling, and the
// Storybook colour-scheme switch. Loaded in iframe.html for every canvas.
const DARK_KEY = "beercss-blazor:home-dark";
const PALETTE_KEY = "beercss-blazor:home-palette";
const FRAME_LIGHT = "preferes-color-scheme-light";
const FRAME_DARK = "preferes-color-scheme-dark";

let viewportMedia = null;
let viewportHandler = null;

function readDark() {
    try {
        const value = localStorage.getItem(DARK_KEY);
        return value === null ? null : value === "true";
    } catch {
        return null;
    }
}

function applyFrameTheme(isDark) {
    let doc;
    try {
        doc = window.top?.document;
    } catch {
        return;
    }

    if (!doc) {
        return;
    }

    const targets = [...doc.querySelectorAll(`.${FRAME_LIGHT}, .${FRAME_DARK}`)];
    const fallback = doc.querySelector(".color-scheme-container");
    if (fallback) {
        targets.push(fallback);
    }

    if (!targets.length && doc === document) {
        return;
    }

    for (const target of new Set(targets)) {
        target.classList.remove(FRAME_LIGHT, FRAME_DARK);
        target.classList.add(isDark ? FRAME_DARK : FRAME_LIGHT);
    }
}

function restoreFrameTheme() {
    const dark = readDark();
    if (dark !== null) {
        applyFrameTheme(dark);
    }
}

async function getMaterialDynamicColors() {
    for (let attempt = 0; attempt < 120; attempt++) {
        if (typeof globalThis.materialDynamicColors === "function") {
            return globalThis.materialDynamicColors;
        }

        await new Promise(resolve => setTimeout(resolve, 50));
    }

    throw new Error("material-dynamic-colors is not loaded");
}

export function getStoredDark() {
    return readDark();
}

export function saveDark(isDark) {
    try {
        localStorage.setItem(DARK_KEY, isDark ? "true" : "false");
    } catch {
    }

    applyFrameTheme(isDark);
}

export function getStoredPalette() {
    try {
        return localStorage.getItem(PALETTE_KEY);
    } catch {
        return null;
    }
}

export function savePalette(json) {
    try {
        localStorage.setItem(PALETTE_KEY, json);
    } catch {
    }
}

export async function generateThemeFromColor(color) {
    const materialDynamicColors = await getMaterialDynamicColors();
    const theme = await materialDynamicColors(color);
    return JSON.stringify(theme);
}

export async function generateThemeFromFile(base64, contentType) {
    const materialDynamicColors = await getMaterialDynamicColors();
    const binary = atob(base64);
    const bytes = new Uint8Array(binary.length);
    for (let index = 0; index < binary.length; index++) {
        bytes[index] = binary.charCodeAt(index);
    }

    const file = new File([bytes], "theme-image", {
        type: contentType || "application/octet-stream",
    });
    const theme = await materialDynamicColors(file);
    return JSON.stringify(theme);
}

export function isNarrow() {
    return window.matchMedia("(max-width: 600px)").matches;
}

export function watchViewport(dotNetRef) {
    unwatchViewport();
    viewportMedia = window.matchMedia("(max-width: 600px)");
    viewportHandler = event => {
        dotNetRef.invokeMethodAsync("OnHomeViewportChanged", event.matches).catch(() => { });
    };
    viewportMedia.addEventListener("change", viewportHandler);
}

export function unwatchViewport() {
    if (viewportMedia && viewportHandler) {
        viewportMedia.removeEventListener("change", viewportHandler);
    }

    viewportMedia = null;
    viewportHandler = null;
}

export function scrollToSection(id) {
    setTimeout(() => {
        document.getElementById(id)?.scrollIntoView({ behavior: "smooth", block: "start" });
    }, 180);
}

globalThis.homeStory = {
    getStoredDark,
    saveDark,
    getStoredPalette,
    savePalette,
    generateThemeFromColor,
    generateThemeFromFile,
    isNarrow,
    watchViewport,
    unwatchViewport,
    scrollToSection,
};

restoreFrameTheme();
