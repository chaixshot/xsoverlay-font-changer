if (window.XSOverlayFontChanger_Setting)
    return 'XSOverlayFontChanger_Setting already injected';
window.XSOverlayFontChanger_Setting = true;

try {

const Ui = window.Ui;
const Api = window.Api;

// --- Configuration ---
const CONFIG = {
    pageId: 'Page_XSOverlayFONTCHANGER',
    pageName: 'Font Changer',
    pageIcon: 'bi-fonts',
    targetIndex: 0
};

// --- Inject @font-face rules for system fonts ---
const knownFonts = [<<FontList>>];
const fontSet = new Set(knownFonts);
const fontStyleId = 'xso-font-faces';
let fontStyle = document.getElementById(fontStyleId);
if (!fontStyle) {
    fontStyle = document.createElement('style');
    fontStyle.id = fontStyleId;
    document.head.appendChild(fontStyle);
}
fontStyle.textContent = `<<FontFaceCSS>>`;
document.addEventListener('click', () => {
    document.querySelectorAll('*').forEach(el => {
        if (el.children.length === 0) {
            const text = el.textContent ? el.textContent.trim() : '';
            if (fontSet.has(text)) {
                el.style.setProperty('font-family', `"${text}", sans-serif`, 'important');
            }
        }
    });
});

const SECTIONS = [
    {
        name: 'Keyboard', priority: 1, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.KeyboardEnable', name: 'Enable', description: 'Apply Keyboard font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.KeyboardName', name: 'Font', description: 'Keyboard font name.', default: '<<KeyboardFont>>', options: knownFonts },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.KeyboardScale', name: 'Scale', description: 'Keyboard font scale multiplier.', default: 1.0, options: [0.3, 2.0, 0.1], unit: 'x' },
        ]
    },
    {
        name: 'Notification', priority: 2, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.NotificationEnable', name: 'Enable', description: 'Apply Notification font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.NotificationName', name: 'Font', description: 'Notification font name.', default: '<<NotificationFont>>', options: knownFonts },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.NotificationScale', name: 'Scale', description: 'Notification font scale multiplier.', default: 1.0, options: [0.3, 2.0, 0.1], unit: 'x' },
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.NotificationTestSmall', name: 'Test Small'},
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.NotificationTestLarge', name: 'Test Large'},
        ]
    },
    {
        name: 'Settings', priority: 3, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.SettingsEnable', name: 'Enable', description: 'Apply Settings font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.SettingsName', name: 'Font', description: 'Settings font name.', default: '<<SettingsFont>>', options: knownFonts },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.SettingsScale', name: 'Scale', description: 'Settings font scale multiplier.', default: 1.0, options: [0.3, 2.0, 0.1], unit: 'x' },
        ]
    },
    {
        name: 'Tooltip', priority: 4, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.TooltipEnable', name: 'Enable', description: 'Apply Tooltip font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.TooltipName', name: 'Font', description: 'Tooltip font name.', default: '<<TooltipFont>>', options: knownFonts },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.TooltipScale', name: 'Scale', description: 'Tooltip font scale multiplier.', default: 1.0, options: [0.3, 2.0, 0.1], unit: 'x' },
        ]
    },
    {
        name: 'Window Settings', priority: 5, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.WindowSettingsEnable', name: 'Enable', description: 'Apply Window Overlay modification patching.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.WindowSettingsName', name: 'Font', description: 'Window Overlay font name.', default: '<<WindowSettingsFont>>', options: knownFonts },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.WindowSettingsScale', name: 'Scale', description: 'Window Overlay font scale multiplier.', default: 1.0, options: [0.3, 2.0, 0.1], unit: 'x' },
        ]
    },
    {
        name: 'Wrist', priority: 6, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.WristEnable', name: 'Enable', description: 'Apply Wrist font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.WristName', name: 'Font', description: 'Wrist font name.', default: '<<WristFont>>', options: knownFonts },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.WristScale', name: 'Scale', description: 'Wrist font scale multiplier.', default: 1.0, options: [0.3, 2.0, 0.1], unit: 'x' },
        ]
    },
    {
        name: 'About', priority: 7, settings: [
            { type: Ui.ComponentType.Text, description: '<br>Version: <<Version>>'},
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.CheckForUpdate', name: 'Check for Updates', description: 'Check for the latest version of XSOverlay Font Changer.'},
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.OpenGitHub', name: 'Open GitHub', description: 'Visit the XSOverlay Font Changer GitHub page.'},
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.UpdateNotification', name: 'Update Notification', description: 'Receive update notification when update are available.', default: true },
        ]
    }
];

// --- Language Map Interceptor for HTML Descriptions ---
const registerLanguageKeys = (map) => {
    if (!map)
        return;
    SECTIONS.forEach(s => {
        s.settings.forEach(set => {
            if (set.description) {
                map[set.description] = set.description;
            }
            if (set.name) {
                map[set.name] = set.name;
            }
        });
    });
};

if (window.context) {
    if (window.context.languageMap) {
        registerLanguageKeys(window.context.languageMap);
    }
    let currentLanguageMap = window.context.languageMap;
    try {
        Object.defineProperty(window.context, 'languageMap', {
            get() {
                return currentLanguageMap;
            },
            set(newMap) {
                currentLanguageMap = newMap;
                if (newMap) {
                    registerLanguageKeys(newMap);
                }
            },
            configurable: true,
            enumerable: true
        });
    } catch (e) {
        console.warn('[XSOverlayFontChanger] Could not hook context.languageMap:', e);
    }
}

const sidebar = document.querySelector('.side-bar-button-container');
const wrapper = document.querySelector('.page-wrapper');
if (!sidebar || !wrapper || document.getElementById(CONFIG.pageId))
    return 'XSOverlayFontChanger_Setting skipped';

// --- Sidebar Navigation Button ---
const existingBtns = Array.from(sidebar.querySelectorAll('.side-bar-button'));

const navBtn = Ui.CreateElement(sidebar, 'button', ['side-bar-button']);
Ui.CreateElement(navBtn, 'i', ['side-bar-button-icon', 'theme-font-contrast', 'bi', CONFIG.pageIcon]);
const navLabel = Ui.CreateElement(navBtn, 'div', ['side-bar-button-text']);
navLabel.innerHTML = CONFIG.pageName;

if (CONFIG.targetIndex !== null && CONFIG.targetIndex < existingBtns.length) {
    const referenceNodeForButton = existingBtns[CONFIG.targetIndex];
    sidebar.insertBefore(navBtn, referenceNodeForButton);
    const newDivider = Ui.CreateElement(sidebar, 'div', ['sidebar-divider']);
    sidebar.insertBefore(newDivider, navBtn.nextSibling);
}

// --- Settings Page Layout ---
const pageRoot = Ui.CreateElement(wrapper, 'div', ['page-container', 'theme-dark']);
pageRoot.id = CONFIG.pageId;
pageRoot.style.animation = '0.3s ease fade-out forwards';

const header = Ui.CreateElement(pageRoot, 'div', ['page-header']);
const headerText = Ui.CreateElement(header, 'div', ['page-header-text']);
headerText.innerHTML = CONFIG.pageName;

// --- Setting Builder Helper ---
const addSetting = (sectionObj, type, id, name, desc, defaultValue, opts, opts1) => {
    const setting = new Ui.Setting(type, name, desc, defaultValue, opts, opts1);
    setting.internalName = id;
    setting.sectionID = sectionObj.Name;

    const componentCreators = {
        [Ui.ComponentType.Toggle]: () => Ui.Toggle(setting, defaultValue, opts, sectionObj.Background),
        [Ui.ComponentType.Button]: () => Ui.Button(setting, sectionObj.Background),
        [Ui.ComponentType.Slider]: () => {
            Ui.Slider(setting, defaultValue, opts, opts1, sectionObj.Background, 300);
            const el = document.getElementById(id);
            if (el) Ui.UpdateSliderUI(el, defaultValue);
        },
        [Ui.ComponentType.Dropdown]: () => {
            if (Ui.SettingDropdown) {
                Ui.SettingDropdown(setting, defaultValue, opts, sectionObj.Background, 300);
            } else if (Ui.Dropdown) {
                Ui.Dropdown(sectionObj.Background, 'down', opts, defaultValue, 38, 7, 300);
            }
        }
    };

    if (componentCreators[type]) componentCreators[type]();
    if (desc || type === Ui.ComponentType.Text) {
        const descId = id ? id + '_Desc' : null;
        Ui.Description(sectionObj.Background, desc || '', true, descId);
        const descEl = descId
            ? document.getElementById(descId)
            : sectionObj.Background.querySelector('.description-container:last-child .description-text');
        if (descEl && desc) {
            descEl.innerHTML = desc;
        }
    }

    Ui.Divider(sectionObj.Background, 'divider', id);
};

// --- Build Sections ---
SECTIONS.forEach((s) => {
    const sectionName = s.name ? s.name.trim() : '';
    const section = new Ui.Section(s.name, s.priority, pageRoot);
    const bg = section.Background;

    bg.style.marginTop = '45px';

    const secHeader = document.createElement('div');
    secHeader.className = 'page-section-text custom-font-header';
    secHeader.setAttribute('role', 'button');
    secHeader.dataset.xsoComponent = 'button';
    secHeader.style.cssText = 'cursor:pointer; display:flex; justify-content:space-between; align-items:center; user-select:none; transition:font-weight 0.1s ease, transform 0.1s ease; transform-origin:left center;';

    const titleSpan = document.createElement('span');
    titleSpan.textContent = sectionName;
    secHeader.appendChild(titleSpan);

    const indicator = document.createElement('i');
    indicator.className = 'bi bi-chevron-down theme-font-contrast';
    indicator.style.cssText = 'transition:transform 0.2s ease; margin-left:5px; transform:rotate(-90deg);';

    const isCollapsible = sectionName && !sectionName.includes('hidden') && sectionName !== '_' && sectionName !== 'About';
    if (isCollapsible) {
        secHeader.appendChild(indicator);
    }

    bg.appendChild(secHeader);

    s.settings.forEach(set => {
        addSetting(section, set.type, set.id, set.name, set.description, set.default, set.options, set.unit);
    });

    if (isCollapsible) {
        secHeader.addEventListener('mouseenter', () => {
            secHeader.style.fontWeight = 'bold';
            secHeader.style.transform = 'scale(1.15)';
        });

        secHeader.addEventListener('mouseleave', () => {
            secHeader.style.fontWeight = '';
            secHeader.style.transform = 'scale(1)';
        });

        const setSectionVisibility = (isCollapsed) => {
            bg.classList.toggle('section-collapsed', isCollapsed);
            indicator.style.transform = isCollapsed ? 'rotate(-90deg)' : 'rotate(0deg)';

            bg.querySelectorAll('.page-section-text:not(.custom-font-header)').forEach(el => el.remove());

            Array.from(bg.children).forEach(child => {
                if (child !== secHeader && !secHeader.contains(child)) {
                    if (isCollapsed) {
                        child.style.setProperty('display', 'none', 'important');
                    } else {
                        child.style.removeProperty('display');
                    }
                }
            });
        };

        secHeader.addEventListener('click', () => {
            const rectBefore = secHeader.getBoundingClientRect().top;
            const isCurrentlyCollapsed = bg.classList.contains('section-collapsed');

            setSectionVisibility(!isCurrentlyCollapsed);

            const rectAfter = secHeader.getBoundingClientRect().top;
            pageRoot.scrollTop += (rectAfter - rectBefore);
        });

        const initCollapse = () => setSectionVisibility(true);
        initCollapse();
        requestAnimationFrame(initCollapse);
        setTimeout(initCollapse, 50);
        setTimeout(initCollapse, 200);
    }
});

// --- Navigation Management ---
const pageKey = 'XSOverlayFontChanger';

function registerCustomPage() {
    if (window.context) {
        if (window.context.sidebarButtons && !window.context.sidebarButtons[pageKey]) {
            window.context.sidebarButtons[pageKey] = navBtn;
        }
        if (window.context.SettingsLayout && !window.context.SettingsLayout[pageKey]) {
            window.context.SettingsLayout[pageKey] = {};
        }
        if (window.context.Settings && Array.isArray(window.context.Settings.UiPages)) {
            const pages = window.context.Settings.UiPages;
            let pageObj = pages.find(p => p && p.Name === pageKey);
            if (!pageObj) {
                pageObj = { Name: pageKey, Sections: [], UiRoot: pageRoot };
                pages.push(pageObj);
            } else {
                pageObj.UiRoot = pageRoot;
            }
        }
    }
}

registerCustomPage();

function updateHtmlDescriptions() {
    pageRoot.querySelectorAll('.description-text').forEach(el => {
        const key = el.getAttribute('translationKey');
        if (key && key.includes('<')) {
            el.innerHTML = window.TextConvert?.tmpToHtml(key) ?? key;
        }
    });
}

let lastActivationTime = 0;
function activateCustomPage() {
    const now = Date.now();
    if (now - lastActivationTime < 200)
        return;
    lastActivationTime = now;

    registerCustomPage();
    updateHtmlDescriptions();

    if (typeof window.OnSwitchPage === 'function') {
        window.OnSwitchPage(pageKey);
    }

    wrapper.querySelectorAll('.page-container, .page-container-no-overflow').forEach(p => {
        if (p !== pageRoot) {
            p.style.animation = '0.3s ease fade-out forwards';
        }
    });

    pageRoot.style.animation = 'none';
    void pageRoot.offsetHeight;
    pageRoot.style.animation = '0.3s ease fade-in forwards';

    sidebar.querySelectorAll('.side-bar-button').forEach(b => {
        const isTarget = (b === navBtn);
        b.classList.toggle('side-bar-button-selected', isTarget);
        if (b.firstElementChild) {
            b.firstElementChild.classList.toggle('selected-icon', isTarget);
        }
    });
}

navBtn.addEventListener('click', (e) => {
    setTimeout(() => navBtn.blur(), 150);
    activateCustomPage();
    e.preventDefault();
});

navBtn.addEventListener('pointerup', (e) => {
    if (e.button === 0) {
        activateCustomPage();
    }
});

// --- Settings Sync Listener ---
if (Api.Client && Api.Client.Socket) {
    if (Api.Client.Socket.readyState === WebSocket.OPEN) {
        Api.Send(Api.Commands.RequestGetSettings, null, null);
    }
}

return 'XSOverlayFontChanger_Setting injected';
} catch (err) {
    window.XSOverlayFontChanger_Setting = false;
    console.error('[XSOverlayFontChanger] setting.js error:', err);
}
