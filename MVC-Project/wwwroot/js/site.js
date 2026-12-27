// Route · Gym Management — small UI helpers (no framework needed)
(function () {
    // Sidebar toggle on small screens
    document.querySelectorAll("[data-nav-toggle]").forEach(btn =>
        btn.addEventListener("click", () => document.body.classList.toggle("nav-open")));

    // Toasts: close button + auto hide
    document.querySelectorAll(".toast-r").forEach(toast => {
        const hide = () => { toast.classList.add("hide"); setTimeout(() => toast.remove(), 300); };
        toast.querySelector("button")?.addEventListener("click", hide);
        setTimeout(hide, 4500);
    });

    // Confirm before submitting dangerous forms: <form data-confirm="Are you sure?">
    document.querySelectorAll("form[data-confirm]").forEach(form =>
        form.addEventListener("submit", e => { if (!confirm(form.dataset.confirm)) e.preventDefault(); }));

    // Live search: <input data-search="#target"> filters children marked [data-search-item]
    document.querySelectorAll("[data-search]").forEach(input => {
        const target = document.querySelector(input.dataset.search);
        if (!target) return;
        input.addEventListener("input", () => {
            const q = input.value.trim().toLowerCase();
            target.querySelectorAll("[data-search-item]").forEach(item =>
                item.classList.toggle("hidden", !item.textContent.toLowerCase().includes(q)));
        });
    });

    // Status tabs: <div class="tabs" data-tabs="#target"><button data-filter="Upcoming">
    document.querySelectorAll("[data-tabs]").forEach(tabs => {
        const target = document.querySelector(tabs.dataset.tabs);
        tabs.querySelectorAll("button").forEach(btn => btn.addEventListener("click", () => {
            tabs.querySelectorAll("button").forEach(b => b.classList.toggle("active", b === btn));
            const f = btn.dataset.filter;
            target.querySelectorAll("[data-status]").forEach(item =>
                item.classList.toggle("hidden", f !== "All" && item.dataset.status !== f));
        }));
    });

    // Photo preview on the create member form
    document.querySelectorAll("[data-photo-input]").forEach(input => {
        const preview = document.querySelector(input.dataset.photoInput);
        input.addEventListener("change", () => {
            const file = input.files && input.files[0];
            if (!file || !preview) return;
            if (preview instanceof HTMLImageElement) {
                if (preview.dataset.previewUrl) URL.revokeObjectURL(preview.dataset.previewUrl);
                preview.dataset.previewUrl = URL.createObjectURL(file);
                preview.src = preview.dataset.previewUrl;
                preview.alt = "Selected photo";
            }
        });
    });
    // Keep session number and date/time fields readable with English numerals.
    document.querySelectorAll("[data-session-capacity]").forEach(input => {
        const display = document.getElementById("CapacityDisplay");
        if (!display) return;
        const updateDisplay = () => { display.textContent = input.value; };
        input.addEventListener("input", updateDisplay);
        updateDisplay();
    });

    document.querySelectorAll("[data-session-datetime-text]").forEach(textInput => {
        const nativeInput = document.getElementById(textInput.dataset.sessionDatetimeText);
        if (!nativeInput) return;

        const showNativeValue = () => {
            const match = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/.exec(nativeInput.value);
            if (!match) {
                textInput.value = "";
                return;
            }

            const [, year, month, day, hourText, minute] = match;
            const hour = Number(hourText);
            const period = hour >= 12 ? "PM" : "AM";
            const hour12 = String(hour % 12 || 12).padStart(2, "0");
            textInput.value = `${month}/${day}/${year} ${hour12}:${minute} ${period}`;
        };

        const updateNativeValue = () => {
            const match = /^(\d{2})\/(\d{2})\/(\d{4})\s+(\d{1,2}):(\d{2})\s*(AM|PM)$/i.exec(textInput.value.trim());
            if (!match) {
                nativeInput.value = "";
                return;
            }

            const [, month, day, year, hourText, minute, periodText] = match;
            const monthNumber = Number(month);
            const dayNumber = Number(day);
            const hourNumber = Number(hourText);
            const minuteNumber = Number(minute);
            const dateCheck = new Date(Date.UTC(Number(year), monthNumber - 1, dayNumber));
            if (dateCheck.getUTCFullYear() !== Number(year)
                || dateCheck.getUTCMonth() + 1 !== monthNumber
                || dateCheck.getUTCDate() !== dayNumber
                || monthNumber < 1 || monthNumber > 12
                || hourNumber < 1 || hourNumber > 12
                || minuteNumber < 0 || minuteNumber > 59) {
                nativeInput.value = "";
                return;
            }

            let hour24 = hourNumber % 12;
            if (periodText.toUpperCase() === "PM") hour24 += 12;
            nativeInput.value = `${year}-${month}-${day}T${String(hour24).padStart(2, "0")}:${minute}`;
        };

        textInput.addEventListener("input", updateNativeValue);
        nativeInput.addEventListener("change", showNativeValue);
        showNativeValue();
    });
})();
