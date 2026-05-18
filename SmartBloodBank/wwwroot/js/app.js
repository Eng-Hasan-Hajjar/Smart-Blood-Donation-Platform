// ==========================================================
// ملف: wwwroot/js/app.js
// المجلد: SmartBloodBank/wwwroot/js/
// الإجراء: أنشئ الملف أو استبدل المحتوى كاملاً
// ==========================================================
'use strict';

// ── Translation Strings ─────────────────────────────────────────────
const I18N = {
    en: {
        // Nav labels
        nav_dashboard: 'Dashboard', nav_donors: 'Donors', nav_donations: 'Donations',
        nav_inventory: 'Inventory', nav_hospitals: 'Hospitals',
        nav_requests: 'Blood Requests', nav_lab: 'Laboratory', nav_reports: 'Reports',
        nav_settings: 'Settings', nav_logout: 'Logout', nav_profile: 'My Profile',
        nav_main: 'Main', nav_donor_section: 'Donors & Donations',
        nav_blood: 'Blood Management', nav_hosp_section: 'Hospitals',
        nav_system: 'System',

        // Page titles & headers
        dashboard: 'Dashboard', donors: 'Donors', donations: 'Donations',
        inventory: 'Blood Inventory', hospitals: 'Hospitals',
        blood_requests: 'Blood Requests', lab: 'Laboratory',

        // Common actions
        add: 'Add', edit: 'Edit', delete: 'Delete', save: 'Save Changes',
        cancel: 'Cancel', confirm: 'Confirm', close: 'Close', search: 'Search...',
        view: 'View', approve: 'Approve', reject: 'Reject', submit: 'Submit',
        create: 'Create New', back: 'Back', print: 'Print', export: 'Export',
        filter: 'Filter', clear: 'Clear',

        // Status labels
        active: 'Active', inactive: 'Inactive', pending: 'Pending',
        approved: 'Approved', rejected: 'Rejected', available: 'Available',
        issued: 'Issued', expired: 'Expired', fulfilled: 'Fulfilled', cancelled: 'Cancelled',
        pending_tests: 'Pending Tests', deferred: 'Deferred', eligible: 'Eligible',
        normal: 'Normal', urgent: 'Urgent',

        // Donor fields
        full_name: 'Full Name', national_id: 'National ID', gender: 'Gender',
        birth_date: 'Birth Date', phone: 'Phone', address: 'Address',
        blood_group: 'Blood Group', rh_factor: 'Rh Factor', weight: 'Weight (kg)',
        last_donation: 'Last Donation', notes: 'Notes', male: 'Male', female: 'Female',
        donor_details: 'Donor Details', donation_history: 'Donation History',
        register_donor: 'Register Donor', edit_donor: 'Edit Donor',
        deferral_type: 'Deferral Type', deferral_reason: 'Reason',
        deferral_temp: 'Temporary', deferral_perm: 'Permanent',
        record_deferral: 'Record Deferral',

        // Donation fields
        donation_type: 'Donation Type', volume: 'Volume (ml)',
        hemoglobin: 'Hemoglobin (g/dL)', whole_blood: 'Whole Blood',
        apheresis: 'Apheresis', session: 'Session',
        record_donation: 'Record Donation',

        // Inventory fields
        unit_number: 'Unit Number', component: 'Component',
        expiry: 'Expiry Date', location: 'Storage Location',
        rbc: 'Red Blood Cells', plasma: 'Plasma', platelets: 'Platelets',

        // Request fields
        hospital: 'Hospital', department: 'Department', priority: 'Priority',
        quantity: 'Quantity (Units)', request_date: 'Request Date',
        submit_request: 'Submit Request',

        // Hospital fields
        city: 'City', hospital_name: 'Hospital Name',
        dept_name: 'Department Name', add_hospital: 'Add Hospital',
        add_dept: 'Add Department', requests: 'Blood Requests',
        total_requests: 'Total Requests',

        // Dashboard labels
        total_donors: 'Total Donors', total_donations: 'Total Donations',
        available_units: 'Available Units', pending_requests: 'Pending Requests',
        recent_donations: 'Recent Donations', blood_inventory: 'Blood Inventory',
        urgent_requests: 'Urgent Requests', expiring_soon: 'Expiring Soon',
        quick_actions: 'Quick Actions', this_month: 'This month',
        units: 'units', days: 'days',

        // Lab
        enter_results: 'Enter Results', test_name: 'Test Name',
        result: 'Result', positive: 'Positive', negative: 'Negative',
        test_date: 'Test Date', finalize: 'Finalize Results',

        // Auth
        username: 'Username', password: 'Password', sign_in: 'Sign In',
        welcome: 'Welcome back',

        // Messages
        saved_ok: 'Saved successfully!',
        deleted_ok: 'Deleted successfully!',
        error: 'An error occurred. Please try again.',
        delete_confirm: 'Are you sure you want to delete this record? This cannot be undone.',
        approve_confirm: 'Are you sure you want to approve this request?',
        reject_confirm: 'Are you sure you want to reject this request?',

        // Misc
        no_data: 'No data found', loading: 'Loading...',
        all: 'All', of: 'of', results: 'results',
        actions: 'Actions', status: 'Status', date: 'Date',
        yes: 'Yes', no: 'No', none: '—',
        dark: 'Dark', light: 'Light',
        lang_ar: 'العربية', lang_en: 'English',
        required: 'Required',
    },

    ar: {
        nav_dashboard: 'لوحة التحكم', nav_donors: 'المتبرعون', nav_donations: 'التبرعات',
        nav_inventory: 'المخزون', nav_hospitals: 'المستشفيات',
        nav_requests: 'طلبات الدم', nav_lab: 'المختبر', nav_reports: 'التقارير',
        nav_settings: 'الإعدادات', nav_logout: 'تسجيل الخروج', nav_profile: 'ملفي الشخصي',
        nav_main: 'الرئيسية', nav_donor_section: 'المتبرعون والتبرعات',
        nav_blood: 'إدارة الدم', nav_hosp_section: 'المستشفيات',
        nav_system: 'النظام',

        dashboard: 'لوحة التحكم', donors: 'المتبرعون', donations: 'التبرعات',
        inventory: 'مخزون الدم', hospitals: 'المستشفيات',
        blood_requests: 'طلبات الدم', lab: 'المختبر',

        add: 'إضافة', edit: 'تعديل', delete: 'حذف', save: 'حفظ التغييرات',
        cancel: 'إلغاء', confirm: 'تأكيد', close: 'إغلاق', search: 'بحث...',
        view: 'عرض', approve: 'موافقة', reject: 'رفض', submit: 'إرسال',
        create: 'إنشاء جديد', back: 'رجوع', print: 'طباعة', export: 'تصدير',
        filter: 'تصفية', clear: 'مسح',

        active: 'نشط', inactive: 'غير نشط', pending: 'معلّق',
        approved: 'مقبول', rejected: 'مرفوض', available: 'متاح',
        issued: 'صادر', expired: 'منتهٍ', fulfilled: 'مكتمل', cancelled: 'ملغي',
        pending_tests: 'قيد الفحص', deferred: 'مؤجَّل', eligible: 'مؤهل',
        normal: 'عادي', urgent: 'عاجل',

        full_name: 'الاسم الكامل', national_id: 'رقم الهوية', gender: 'الجنس',
        birth_date: 'تاريخ الميلاد', phone: 'الهاتف', address: 'العنوان',
        blood_group: 'فصيلة الدم', rh_factor: 'عامل ريسوس', weight: 'الوزن (كجم)',
        last_donation: 'آخر تبرع', notes: 'ملاحظات', male: 'ذكر', female: 'أنثى',
        donor_details: 'تفاصيل المتبرع', donation_history: 'سجل التبرعات',
        register_donor: 'تسجيل متبرع', edit_donor: 'تعديل المتبرع',
        deferral_type: 'نوع الإرجاء', deferral_reason: 'السبب',
        deferral_temp: 'مؤقت', deferral_perm: 'دائم',
        record_deferral: 'تسجيل إرجاء',

        donation_type: 'نوع التبرع', volume: 'الحجم (مل)',
        hemoglobin: 'الهيموغلوبين (g/dL)', whole_blood: 'دم كامل',
        apheresis: 'فصادة', session: 'الجلسة',
        record_donation: 'تسجيل تبرع',

        unit_number: 'رقم الوحدة', component: 'المكوّن',
        expiry: 'تاريخ الانتهاء', location: 'موقع التخزين',
        rbc: 'كريات دم حمراء', plasma: 'بلازما', platelets: 'صفائح دموية',

        hospital: 'المستشفى', department: 'القسم', priority: 'الأولوية',
        quantity: 'الكمية (وحدات)', request_date: 'تاريخ الطلب',
        submit_request: 'تقديم طلب',

        city: 'المدينة', hospital_name: 'اسم المستشفى',
        dept_name: 'اسم القسم', add_hospital: 'إضافة مستشفى',
        add_dept: 'إضافة قسم', requests: 'طلبات الدم',
        total_requests: 'إجمالي الطلبات',

        total_donors: 'إجمالي المتبرعين', total_donations: 'إجمالي التبرعات',
        available_units: 'الوحدات المتاحة', pending_requests: 'الطلبات المعلّقة',
        recent_donations: 'التبرعات الأخيرة', blood_inventory: 'مخزون الدم',
        urgent_requests: 'الطلبات العاجلة', expiring_soon: 'تنتهي قريباً',
        quick_actions: 'إجراءات سريعة', this_month: 'هذا الشهر',
        units: 'وحدة', days: 'يوم',

        enter_results: 'إدخال النتائج', test_name: 'اسم الفحص',
        result: 'النتيجة', positive: 'إيجابي', negative: 'سلبي',
        test_date: 'تاريخ الفحص', finalize: 'إنهاء النتائج',

        username: 'اسم المستخدم', password: 'كلمة المرور',
        sign_in: 'تسجيل الدخول', welcome: 'مرحباً بعودتك',

        saved_ok: 'تم الحفظ بنجاح!',
        deleted_ok: 'تم الحذف بنجاح!',
        error: 'حدث خطأ. يرجى المحاولة مرة أخرى.',
        delete_confirm: 'هل أنت متأكد من حذف هذا السجل؟ لا يمكن التراجع.',
        approve_confirm: 'هل أنت متأكد من الموافقة على هذا الطلب؟',
        reject_confirm: 'هل أنت متأكد من رفض هذا الطلب؟',

        no_data: 'لا توجد بيانات', loading: 'جارٍ التحميل...',
        all: 'الكل', of: 'من', results: 'نتيجة',
        actions: 'الإجراءات', status: 'الحالة', date: 'التاريخ',
        yes: 'نعم', no: 'لا', none: '—',
        dark: 'داكن', light: 'فاتح',
        lang_ar: 'العربية', lang_en: 'English',
        required: 'مطلوب',
    }
};

// ── App Object ──────────────────────────────────────────────────────
const App = {
    lang: localStorage.getItem('sbb_lang') || 'ar',
    theme: localStorage.getItem('sbb_theme') || 'light',

    // Translate
    t(key) { return I18N[this.lang][key] || I18N['en'][key] || key; },

    // ─── Language ───────────────────────────────────────────────────
    setLang(lang) {
        this.lang = lang;
        localStorage.setItem('sbb_lang', lang);
        const isAr = lang === 'ar';
        document.documentElement.lang = lang;
        document.documentElement.dir = isAr ? 'rtl' : 'ltr';
        document.body.classList.toggle('rtl', isAr);

        // Translate all [data-i18n] elements
        document.querySelectorAll('[data-i18n]').forEach(el => {
            const k = el.dataset.i18n;
            const v = this.t(k);
            if (el.tagName === 'INPUT' || el.tagName === 'TEXTAREA') el.placeholder = v;
            else if (el.tagName === 'OPTION') el.textContent = v;
            else el.textContent = v;
        });
        document.querySelectorAll('[data-i18n-ph]').forEach(el => {
            el.placeholder = this.t(el.dataset.i18nPh);
        });
        document.querySelectorAll('[data-i18n-title]').forEach(el => {
            el.title = this.t(el.dataset.i18nTitle);
        });

        // Update lang toggle
        document.querySelectorAll('.lang-tgl .tgl-opt').forEach(b => {
            b.classList.toggle('active', b.dataset.lang === lang);
        });

        // Fire custom event for page-specific updates
        document.dispatchEvent(new CustomEvent('langchange', { detail: { lang } }));
    },

    // ─── Theme ─────────────────────────────────────────────────────
    setTheme(theme) {
        this.theme = theme;
        localStorage.setItem('sbb_theme', theme);
        document.documentElement.setAttribute('data-theme', theme);
        document.querySelectorAll('.theme-tgl .tgl-opt').forEach(b => {
            b.classList.toggle('active', b.dataset.theme === theme);
        });
    },

    // ─── Init ──────────────────────────────────────────────────────
    init() {
        this.setTheme(this.theme);
        this.setLang(this.lang);
        this._sidebar();
        this._dropdowns();
        this._toasts();
        this._confirmForms();
        this._search();
        this._animations();
        this._tableSearch();
    },

    // ─── Sidebar ───────────────────────────────────────────────────
    _sidebar() {
        const sb = document.getElementById('sidebar');
        const ov = document.getElementById('sb-overlay');
        // Restore collapsed state
        if (localStorage.getItem('sbb_sb_col') === '1') sb?.classList.add('collapsed');
        if (ov) ov.addEventListener('click', () => {
            sb?.classList.remove('mob-open'); ov.classList.remove('active');
        });
    },

    // ─── Dropdowns ────────────────────────────────────────────────
    _dropdowns() {
        document.addEventListener('click', e => {
            const tr = e.target.closest('[data-dd]');
            if (tr) {
                e.stopPropagation();
                const m = document.getElementById(tr.dataset.dd);
                if (!m) return;
                const was = m.classList.contains('open');
                document.querySelectorAll('.dd-menu.open').forEach(x => x.classList.remove('open'));
                if (!was) m.classList.add('open');
            } else {
                document.querySelectorAll('.dd-menu.open').forEach(x => x.classList.remove('open'));
            }
        });
    },

    // ─── Toast Container ──────────────────────────────────────────
    _toastEl: null,
    _toasts() {
        this._toastEl = Object.assign(document.createElement('div'), {
            id: 'toast-box',
            style: 'position:fixed;bottom:22px;right:22px;z-index:9999;display:flex;flex-direction:column;gap:10px;max-width:310px;pointer-events:none'
        });
        document.body.appendChild(this._toastEl);
    },

    toast(msg, type = 'success', ms = 3500) {
        const pal = {
            success: { bg: '#16A34A', icon: '✓' },
            error: { bg: '#C00020', icon: '✕' },
            warning: { bg: '#D97706', icon: '⚠' },
            info: { bg: '#1D4ED8', icon: 'ℹ' },
        };
        const p = pal[type] || pal.info;
        const d = Object.assign(document.createElement('div'), {
            style: `display:flex;align-items:center;gap:10px;padding:11px 15px;
              background:${p.bg};color:#fff;border-radius:10px;pointer-events:auto;
              box-shadow:0 4px 14px rgba(0,0,0,.25);font-size:.86rem;
              font-weight:500;font-family:inherit;cursor:pointer;
              animation:fadeIn .25s ease;`,
            innerHTML: `<span style="font-size:1rem">${p.icon}</span><span>${msg}</span>`
        });
        d.onclick = () => d.remove();
        this._toastEl.appendChild(d);
        setTimeout(() => {
            d.style.transition = 'opacity .3s'; d.style.opacity = '0';
            setTimeout(() => d.remove(), 320);
        }, ms);
    },

    // ─── Confirm Delete ─────────────────────────────────────────
    _confirmForms() {
        document.addEventListener('submit', e => {
            const f = e.target;
            if (f.dataset.confirm) {
                e.preventDefault();
                this.confirm(f.dataset.confirm, () => {
                    f.removeAttribute('data-confirm');
                    f.submit();
                });
            }
        });
    },

    confirm(msg, onOk) {
        const wrap = document.createElement('div');
        wrap.style.cssText = 'position:fixed;inset:0;background:rgba(0,0,0,.55);z-index:9998;display:grid;place-items:center;backdrop-filter:blur(4px);animation:fadeIn .18s';
        wrap.innerHTML = `
      <div style="background:var(--card);border:1px solid var(--border);border-radius:16px;
                  padding:26px;max-width:370px;width:92%;box-shadow:var(--sh-lg);font-family:inherit">
        <div style="font-size:2rem;text-align:center;margin-bottom:10px">⚠️</div>
        <p style="color:var(--txt1);font-size:.88rem;text-align:center;line-height:1.65;margin-bottom:18px">${msg}</p>
        <div style="display:flex;gap:10px;justify-content:center">
          <button id="c-cancel" class="btn btn-secondary">${this.t('cancel')}</button>
          <button id="c-ok"     class="btn btn-primary">${this.t('confirm')}</button>
        </div>
      </div>`;
        document.body.appendChild(wrap);
        wrap.querySelector('#c-cancel').onclick = () => wrap.remove();
        wrap.querySelector('#c-ok').onclick = () => { wrap.remove(); onOk(); };
        wrap.addEventListener('click', e => { if (e.target === wrap) wrap.remove(); });
    },

    // ─── Search (filter table rows) ─────────────────────────────
    _search() {
        document.querySelectorAll('[data-search-tbl]').forEach(inp => {
            const tbl = document.getElementById(inp.dataset.searchTbl);
            if (!tbl) return;
            inp.addEventListener('input', () => {
                const q = inp.value.toLowerCase();
                tbl.querySelectorAll('tbody tr').forEach(tr => {
                    tr.style.display = !q || tr.textContent.toLowerCase().includes(q) ? '' : 'none';
                });
            });
        });
    },

    // ─── Inline table search (topbar search) ────────────────────
    _tableSearch() {
        const gs = document.getElementById('global-search');
        if (!gs) return;
        gs.addEventListener('input', () => {
            const q = gs.value.toLowerCase();
            document.querySelectorAll('.dt tbody tr').forEach(tr => {
                tr.style.display = !q || tr.textContent.toLowerCase().includes(q) ? '' : 'none';
            });
        });
    },

    // ─── Entrance animations ─────────────────────────────────────
    _animations() {
        document.querySelectorAll('.stat-card,.card,.fade-in').forEach((el, i) => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(10px)';
            el.style.transition = `opacity .4s ease ${i * 55}ms, transform .4s ease ${i * 55}ms`;
            requestAnimationFrame(() => {
                el.style.opacity = '1';
                el.style.transform = 'translateY(0)';
            });
        });
    },
};

// ── Global helpers ──────────────────────────────────────────────────
function setLang(l) { App.setLang(l); }
function setTheme(t) { App.setTheme(t); }

function toggleSidebar() {
    const sb = document.getElementById('sidebar');
    const ov = document.getElementById('sb-overlay');
    if (window.innerWidth <= 768) {
        sb?.classList.toggle('mob-open');
        ov?.classList.toggle('active');
    } else {
        sb?.classList.toggle('collapsed');
        localStorage.setItem('sbb_sb_col', sb?.classList.contains('collapsed') ? '1' : '0');
    }
}

function fmtDate(s) {
    if (!s) return App.t('none');
    const d = new Date(s);
    return isNaN(d) ? s : d.toLocaleDateString(App.lang === 'ar' ? 'ar-EG' : 'en-GB', {
        year: 'numeric', month: 'short', day: 'numeric'
    });
}

function daysUntil(s) {
    return Math.ceil((new Date(s) - new Date()) / 86400000);
}

function bloodColor(bg) {
    const m = {
        'A+': '#1D4ED8', 'A-': '#2563EB', 'B+': '#7C3AED', 'B-': '#6D28D9',
        'AB+': '#C00020', 'AB-': '#9B1C1C', 'O+': '#16A34A', 'O-': '#15803D'
    };
    return m[bg] || '#64748B';
}

// ── Boot ───────────────────────────────────────────────────────────
document.addEventListener('DOMContentLoaded', () => App.init());