if (window.XSOverlayFontChanger_Setting) return 'XSOverlayFontChanger_Setting already injected';
window.XSOverlayFontChanger_Setting = true;

// --- Configuration ---
const CONFIG = {
    pageId: 'Page_XSOverlayFONTCHANGER',
    pageName: 'Font Changer',
    pageIcon: 'bi-fonts',
    targetIndex: 0 // 0 for top, 1 for after General, etc.
};

const SECTIONS = [
    {
        name: 'Keyboard', priority: 1, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.KeyboardEnable', name: 'Enable', description: 'Apply Keyboard font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.KeyboardName', name: 'Font', description: 'Keyboard font name.', default: '<<KeyboardFont>>', options: [<<FontList>>] },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.KeyboardScale', name: 'Scale', description: 'Keyboard font scale.', default: 0.0, options: [-10.0, 10.0, 0.2], unit: 'Pixle' },
        ]
    },
    {
        name: 'Notification', priority: 2, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.NotificationEnable', name: 'Enable', description: 'Apply Notification font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.NotificationName', name: 'Font', description: 'Notification font name.', default: '<<NotificationFont>>', options: [<<FontList>>] },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.NotificationScale', name: 'Scale', description: 'Notification font scale.', default: 0.0, options: [-5.0, 5.0, 0.5], unit: 'Pixle' },
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.NotificationTestSmall', name: 'Test Small'},
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.NotificationTestLarge', name: 'Test Large'},
        ]
    },
    {
        name: 'Settings', priority: 3, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.SettingsEnable', name: 'Enable', description: 'Apply Settings font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.SettingsName', name: 'Font', description: 'Settings font name.', default: '<<SettingsFont>>', options: [<<FontList>>] },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.SettingsScale', name: 'Scale', description: 'Settings font scale.', default: 0.0, options: [-5.0, 5.0, 0.5], unit: 'Pixle' },
        ]
    },
    {
        name: 'Tooltip', priority: 4, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.TooltipEnable', name: 'Enable', description: 'Apply Tooltip font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.TooltipName', name: 'Font', description: 'Tooltip font name.', default: '<<TooltipFont>>', options: [<<FontList>>] },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.TooltipScale', name: 'Scale', description: 'Tooltip font scale.', default: 0.0, options: [-5.0, 5.0, 0.5], unit: 'Pixle' },
        ]
    },
    {
        name: 'Window Settings', priority: 5, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.WindowSettingsEnable', name: 'Enable', description: 'Apply Window Overlay modificationpatching.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.WindowSettingsName', name: 'Font', description: 'Window Overlay font name.', default: '<<WindowSettingsFont>>', options: [<<FontList>>] },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.WindowSettingsScale', name: 'Scale', description: 'Window Overlay font scale.', default: 0.0, options: [-5.0, 5.0, 0.5], unit: 'Pixle' },
        ]
    },
    {
        name: 'Wrist', priority: 6, settings: [
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.WristEnable', name: 'Enable', description: 'Apply Wrist font modification.', default: true },
            { type: Ui.ComponentType.Dropdown, id: 'XSOverlayFontChanger.WristName', name: 'Font', description: 'Wrist font name.', default: '<<WristFont>>', options: [<<FontList>>] },
            { type: Ui.ComponentType.Slider, id: 'XSOverlayFontChanger.WristScale', name: 'Scale', description: 'Wrist font scale.', default: 0.0, options: [-5.0, 5.0, 0.5], unit: 'Pixle' },
        ]
    },
    {
        name: 'About', priority: 5, settings: [
            { type: Ui.ComponentType.Text, description: '<br>Version: <<Version>>'},
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.CheckForUpdate', name: 'Check for Updates', description: 'Check for the latest version of XSOverlay Font Changer.'},
            { type: Ui.ComponentType.Button, id: 'XSOverlayFontChanger.OpenGitHub', name: 'Open GitHub', description: 'Visit the XSOverlay Font Changer GitHub page.'},
            { type: Ui.ComponentType.Toggle, id: 'XSOverlayFontChanger.UpdateNotification', name: 'Update Notification', description: 'Receive update notification when update are available.', default: true },
        ]
    }
];

const sidebar = document.querySelector('.side-bar-button-container');
const wrapper = document.querySelector('.page-wrapper');
if (!sidebar || !wrapper || document.getElementById(CONFIG.pageId)) return;

// --- Sidebar Navigation Button ---
const existingBtns = Array.from(sidebar.querySelectorAll('.side-bar-button'));

const navBtn = Ui.CreateElement(sidebar, 'button', ['side-bar-button']);
Ui.CreateElement(navBtn, 'i', ['side-bar-button-icon', 'theme-font-contrast', 'bi', CONFIG.pageIcon]);
const navLabel = Ui.CreateElement(navBtn, 'div', ['side-bar-button-text']);
navLabel.innerHTML = CONFIG.pageName;

let referenceNodeForButton = null;
if (CONFIG.targetIndex !== null && CONFIG.targetIndex < existingBtns.length) {
    referenceNodeForButton = existingBtns[CONFIG.targetIndex];
    sidebar.insertBefore(navBtn, referenceNodeForButton);
}

if (CONFIG.targetIndex !== null && CONFIG.targetIndex < existingBtns.length) {
    const newDivider = Ui.CreateElement(sidebar, 'div', ['sidebar-divider']);
    sidebar.insertBefore(newDivider, navBtn.nextSibling);
}

// --- Settings Page Layout ---
const pageRoot = Ui.CreateElement(wrapper, 'div', ['page-container', 'theme-dark']);
pageRoot.id = CONFIG.pageId;
pageRoot.style.cssText = 'position:absolute; opacity:0; pointer-events:none;';

const header = Ui.CreateElement(pageRoot, 'div', ['page-header']);
const headerText = Ui.CreateElement(header, 'div', ['page-header-text']);
headerText.innerHTML = CONFIG.pageName;

// --- Setting Builder Helper ---
const addSetting = (sectionObj, type, id, name, desc, defaultValue, opts, opts1) => {
    const setting = new Ui.Setting(type, name, desc, defaultValue, opts, opts1);
    setting.internalName = id;
    setting.sectionID = sectionObj.Name;

    const componentCreators = {
        [Ui.ComponentType.Toggle]: () => Ui.Toggle(setting, name, defaultValue, null, sectionObj.Background),
        [Ui.ComponentType.Button]: () => Ui.Button(setting, sectionObj.Background),
        [Ui.ComponentType.Slider]: () => {
            Ui.Slider(setting, name, defaultValue, opts, opts1, sectionObj.Background, 300);
            const el = document.getElementById(id);
            if (el) Ui.UpdateSliderUI(el, defaultValue);
        },
        [Ui.ComponentType.Dropdown]: () => {
            Ui.Dropdown(setting, name, defaultValue, opts, sectionObj.Background, 300);
            const el = document.getElementById(id);
            if (el) {
                const options = el.querySelectorAll('.selectopt');
                for (const opt of options) {
                    if (opt.getAttribute('internalName') === defaultValue || opt.getAttribute('index') === String(defaultValue)) {
                        opt.checked = true;
                        break;
                    }
                }
            }
        }
    };

    if (componentCreators[type]) componentCreators[type]();
    if (desc || type === Ui.ComponentType.Text) Ui.Description(sectionObj.Background, desc || '', id + '_Desc');

    Ui.Divider(sectionObj.Background, 'divider');
};

// --- Build Sections ---
SECTIONS.forEach(s => {
    const sectionName = s.name ? s.name.trim() : '';
    const section = new Ui.Section(s.name, s.priority, pageRoot);
    const bg = section.Background;

    bg.style.marginTop = '45px';

    // Create dedicated custom header element
    const header = document.createElement('div');
    header.className = 'page-section-text custom-tweak-header';
    header.style.cssText = 'cursor:pointer; display:flex; justify-content:space-between; align-items:center; user-select:none; transition:font-weight 0.1s ease, transform 0.1s ease; transform-origin:left center;';
    
    const titleSpan = document.createElement('span');
    titleSpan.textContent = sectionName;
    header.appendChild(titleSpan);

    const indicator = document.createElement('i');
    indicator.className = 'bi bi-chevron-down theme-font-contrast';
    indicator.style.cssText = 'transition:transform 0.2s ease; margin-left:5px; transform:rotate(-90deg);';
    
    const isCollapsible = sectionName && !sectionName.includes('hidden') && sectionName !== '_' && sectionName !== 'About';
    if (isCollapsible) {
        header.appendChild(indicator);
    }

    bg.appendChild(header);

    // Build setting elements
    s.settings.forEach(set => {
        addSetting(section, set.type, set.id, set.name, set.description, set.default, set.options, set.unit);
    });

    if (isCollapsible) {
        header.addEventListener('mouseenter', () => {
            window.vuplex.postMessage('XSOverlayTweak-Haptic-Hover');
            header.style.fontWeight = 'bold';
            header.style.transform = 'scale(1.15)';
        });

        header.addEventListener('mouseleave', () => {
            header.style.fontWeight = '';
            header.style.transform = 'scale(1)';
        });

        // Toggle visibility for all elements in bg except the custom header
        const setSectionVisibility = (isCollapsed) => {
            bg.classList.toggle('section-collapsed', isCollapsed);
            indicator.style.transform = isCollapsed ? 'rotate(-90deg)' : 'rotate(0deg)';
            
            // Remove framework duplicate headers
            bg.querySelectorAll('.page-section-text:not(.custom-tweak-header)').forEach(el => el.remove());

            // Target all children of bg directly
            Array.from(bg.children).forEach(child => {
                if (child !== header && !header.contains(child)) {
                    if (isCollapsed) {
                        child.style.setProperty('display', 'none', 'important');
                    } else {
                        child.style.removeProperty('display');
                    }
                }
            });
        };

        header.addEventListener('click', () => {
            const rectBefore = header.getBoundingClientRect().top;
            const isCurrentlyCollapsed = bg.classList.contains('section-collapsed');

            setSectionVisibility(!isCurrentlyCollapsed);

            const rectAfter = header.getBoundingClientRect().top;
            pageRoot.scrollTop += (rectAfter - rectBefore);
        });

        // Run initial collapse across execution cycles
        const initCollapse = () => setSectionVisibility(true);
        initCollapse();
        requestAnimationFrame(initCollapse);
        setTimeout(initCollapse, 50);
        setTimeout(initCollapse, 200);
    }
});

// --- Navigation Helpers ---
const openCustomPage = () => {
    wrapper.querySelectorAll('.page-container, .page-container-no-overflow').forEach(p => {
        if (p !== pageRoot) {
            p.style.animation = '0.3s ease fade-out forwards';
            p.style.pointerEvents = 'none';
        }
    });

    pageRoot.style.animation = '0.3s ease fade-in forwards';
    pageRoot.style.pointerEvents = 'auto';

    // Highlight only custom sidebar button
    sidebar.querySelectorAll('.side-bar-button').forEach(b => {
        const isTarget = b === navBtn;
        b.classList.toggle('side-bar-button-selected', isTarget);
        if (b.firstElementChild) b.firstElementChild.classList.toggle('selected-icon', isTarget);
    });
};

const hideCustomPage = () => {
    pageRoot.style.animation = '0.3s ease fade-out forwards';
    pageRoot.style.pointerEvents = 'none';

    wrapper.querySelectorAll('.page-container, .page-container-no-overflow').forEach(p => {
        if (p !== pageRoot) {
            p.style.pointerEvents = 'auto';
        }
    });

    // Remove active highlight from custom sidebar button
    navBtn.classList.remove('side-bar-button-selected');
    if (navBtn.firstElementChild) {
        navBtn.firstElementChild.classList.remove('selected-icon');
    }
};

// --- Sidebar Event Listener ---
sidebar.addEventListener('click', (e) => {
    const btn = e.target.closest('.side-bar-button');
    if (!btn) return;

    if (btn === navBtn) {
        openCustomPage();
    } else {
        hideCustomPage();
        
        // Highlight active native button
        sidebar.querySelectorAll('.side-bar-button').forEach(b => {
            const isTarget = b === btn;
            b.classList.toggle('side-bar-button-selected', isTarget);
            if (b.firstElementChild) b.firstElementChild.classList.toggle('selected-icon', isTarget);
        });
    }
});

// --- Switch Tab Listener ---
Api.Client.Socket.addEventListener('message', function message(msg) {
    var decoded = Api.Parse(msg);
    switch (decoded.Command) {
        case 'ShowSettingsPage': {
            hideCustomPage();
            break;
        }
    }
});

return 'XSOverlayTweak_Setting injected';