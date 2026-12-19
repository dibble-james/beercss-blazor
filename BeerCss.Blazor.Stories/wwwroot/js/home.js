// Home story helpers: browser storage, generated palettes, smooth section scrolling, and the
// Storybook colour-scheme switch. Loaded in iframe.html for every canvas.
const DARK_KEY = "beercss-blazor:home-dark";
const PALETTE_KEY = "beercss-blazor:home-palette";
const FRAME_LIGHT = "preferes-color-scheme-light";
const FRAME_DARK = "preferes-color-scheme-dark";
const FRAME_SELECTOR = `.${FRAME_LIGHT}, .${FRAME_DARK}, .color-scheme-container`;
const NARROW_QUERY = "(max-width: 600px)";

let viewportMedia = null;
let viewportHandler = null;

function read(key) {
    try {
        return localStorage.getItem(key);
    } catch {
        return null;
    }
}

function write(key, value) {
    try {
        localStorage.setItem(key, value);
    } catch {
    }
}

function readDark() {
    const value = read(DARK_KEY);
    return value === null ? null : value === "true";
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

    for (const target of doc.querySelectorAll(FRAME_SELECTOR)) {
        target.classList.remove(FRAME_LIGHT, FRAME_DARK);
        target.classList.add(isDark ? FRAME_DARK : FRAME_LIGHT);
    }
}

function readQueryDark() {
    const value = new URLSearchParams(window.location.search).get("theme");
    if (value === null) {
        return null;
    }

    const mode = value.toLowerCase();
    if (mode === "dark") {
        return true;
    }

    if (mode === "light") {
        return false;
    }

    return null;
}

function restoreFrameTheme() {
    const dark = readQueryDark() ?? readDark();
    if (dark !== null) {
        applyFrameTheme(dark);
    }
}

function getStoredDark() {
    return readDark();
}

function saveDark(isDark) {
    write(DARK_KEY, isDark ? "true" : "false");
    applyFrameTheme(isDark);
}

function getStoredPalette() {
    return read(PALETTE_KEY);
}

function savePalette(json) {
    write(PALETTE_KEY, json);
}

async function generateTheme(source) {
    if (typeof globalThis.materialDynamicColors !== "function") {
        throw new Error("material-dynamic-colors is not loaded");
    }

    return JSON.stringify(await globalThis.materialDynamicColors(source));
}

function generateThemeFromColor(color) {
    return generateTheme(color);
}

function generateThemeFromFile(base64, contentType) {
    const bytes = Uint8Array.from(atob(base64), char => char.charCodeAt(0));
    const file = new File([bytes], "theme-image", {
        type: contentType || "application/octet-stream",
    });
    return generateTheme(file);
}

function watchViewport(dotNetRef) {
    unwatchViewport();
    viewportMedia = window.matchMedia(NARROW_QUERY);
    viewportHandler = event => {
        dotNetRef.invokeMethodAsync("OnHomeViewportChanged", event.matches).catch(() => { });
    };
    viewportMedia.addEventListener("change", viewportHandler);
    return viewportMedia.matches;
}

function unwatchViewport() {
    viewportMedia?.removeEventListener("change", viewportHandler);
    viewportMedia = null;
    viewportHandler = null;
}

function scrollToSection(id) {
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
    watchViewport,
    unwatchViewport,
    scrollToSection,
};

restoreFrameTheme();
