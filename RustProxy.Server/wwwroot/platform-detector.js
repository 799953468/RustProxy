const THEME_STORAGE_KEY = 'rustproxy-theme';

export function detectPlatform() {
    const platform = `${navigator.platform ?? ''} ${navigator.userAgent ?? ''}`.toLowerCase();
    if (platform.includes('win')) {
        return 'windows';
    }
    if (platform.includes('mac')) {
        return 'macos';
    }
    return 'linux';
}

export async function copyText(text) {
    if (navigator.clipboard && window.isSecureContext) {
        await navigator.clipboard.writeText(text);
        return true;
    }

    const textarea = document.createElement('textarea');
    textarea.value = text;
    textarea.setAttribute('readonly', '');
    textarea.style.position = 'fixed';
    textarea.style.top = '-9999px';
    textarea.style.left = '-9999px';
    document.body.appendChild(textarea);
    textarea.focus();
    textarea.select();

    let copied = false;
    try {
        copied = document.execCommand('copy');
    } finally {
        document.body.removeChild(textarea);
    }

    return copied;
}

export function getThemePreference() {
    let isDark = false;
    try {
        const stored = window.localStorage.getItem(THEME_STORAGE_KEY);
        if (stored === 'dark') {
            isDark = true;
        } else if (stored === 'light') {
            isDark = false;
        } else if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            isDark = true;
        }
    } catch {
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            isDark = true;
        }
    }

    document.documentElement.dataset.theme = isDark ? 'dark' : 'light';
    return isDark;
}

export function setThemePreference(isDark) {
    const mode = isDark ? 'dark' : 'light';
    document.documentElement.dataset.theme = mode;
    try {
        window.localStorage.setItem(THEME_STORAGE_KEY, mode);
    } catch {
        // Ignore storage quota or private-mode restrictions.
    }
}
