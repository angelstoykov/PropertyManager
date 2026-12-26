(function () {
    const propertySelect = document.getElementById('propertySelect');
    const unitSelect = document.getElementById('unitSelect');

    if (!propertySelect || !unitSelect) {
        return;
    }

    const defaultUnitOption = '<option value="">-- Select unit --</option>';

    function resetUnitSelect() {
        unitSelect.innerHTML = defaultUnitOption;
        unitSelect.value = '';
        unitSelect.disabled = true;
    }

    function parseDate(value) {
        if (!value) {
            return null;
        }

        const parts = value.split('-').map(Number);
        if (parts.length !== 3 || parts.some(Number.isNaN)) {
            return null;
        }

        return { year: parts[0], month: parts[1], day: parts[2] };
    }

    function formatDate(date) {
        const month = String(date.month).padStart(2, '0');
        const day = String(date.day).padStart(2, '0');
        return `${date.year}-${month}-${day}`;
    }

    function daysInMonth(year, month) {
        return new Date(year, month, 0).getDate();
    }

    function addCalendarMonths(date, months) {
        const totalMonths = date.year * 12 + (date.month - 1) + months;
        const year = Math.floor(totalMonths / 12);
        const month = (totalMonths % 12) + 1;
        const lastDay = daysInMonth(year, month);

        if (date.day <= lastDay) {
            return { year, month, day: date.day };
        }

        if (month === 12) {
            return { year: year + 1, month: 1, day: 1 };
        }

        return { year, month: month + 1, day: 1 };
    }

    function addDays(date, days) {
        const utc = Date.UTC(date.year, date.month - 1, date.day + days);
        const value = new Date(utc);
        return {
            year: value.getUTCFullYear(),
            month: value.getUTCMonth() + 1,
            day: value.getUTCDate()
        };
    }

    function calculateEffectiveTo(effectiveFromValue, termMonthsValue) {
        const effectiveFrom = parseDate(effectiveFromValue);
        const termMonths = Number(termMonthsValue);
        if (!effectiveFrom || !Number.isInteger(termMonths) || termMonths < 1) {
            return '';
        }

        return formatDate(addDays(addCalendarMonths(effectiveFrom, termMonths), -1));
    }

    function bindLeaseDatesForm(form) {
        const effectiveFrom = form.querySelector('.lease-effective-from, #effectiveFrom');
        const termMonths = form.querySelector('.lease-term-months, #termMonths');
        const effectiveTo = form.querySelector('.lease-effective-to, #effectiveTo');

        if (!effectiveFrom || !termMonths || !effectiveTo) {
            return;
        }

        let lastCalculated = calculateEffectiveTo(effectiveFrom.value, termMonths.value);
        let manuallyEdited = Boolean(effectiveTo.value) && effectiveTo.value !== lastCalculated;

        function recalculate(force) {
            const nextValue = calculateEffectiveTo(effectiveFrom.value, termMonths.value);
            if (!nextValue) {
                return;
            }

            if (!force && manuallyEdited && effectiveTo.value && effectiveTo.value !== nextValue) {
                const overwrite = window.confirm('Крайната дата е въведена ръчно. Да се преизчисли ли автоматично?');
                if (!overwrite) {
                    return;
                }
            }

            effectiveTo.value = nextValue;
            lastCalculated = nextValue;
            manuallyEdited = false;
        }

        effectiveFrom.addEventListener('change', function () {
            recalculate(false);
        });
        termMonths.addEventListener('change', function () {
            recalculate(false);
        });
        effectiveTo.addEventListener('change', function () {
            lastCalculated = calculateEffectiveTo(effectiveFrom.value, termMonths.value);
            manuallyEdited = Boolean(effectiveTo.value) && effectiveTo.value !== lastCalculated;
        });
    }

    const leaseSelect = document.getElementById('leaseSelect');
    const leaseDatesGroup = document.getElementById('leaseDatesGroup');
    const addForm = document.getElementById('addRentedUnitForm');

    function syncLeaseDates() {
        if (!leaseSelect || !leaseDatesGroup) {
            return;
        }

        const isNewContract = leaseSelect.value === '';
        leaseDatesGroup.hidden = !isNewContract;
        leaseDatesGroup.querySelectorAll('.lease-date-input').forEach(function (input) {
            input.disabled = !isNewContract;
            if (input.type !== 'checkbox') {
                input.required = isNewContract;
            }
        });
    }

    if (leaseSelect) {
        leaseSelect.addEventListener('change', syncLeaseDates);
        syncLeaseDates();
    }

    if (addForm) {
        bindLeaseDatesForm(addForm);
    }

    document.querySelectorAll('.lease-dates-form').forEach(bindLeaseDatesForm);

    propertySelect.addEventListener('change', async function () {
        const propertyId = propertySelect.value;

        if (!propertyId) {
            resetUnitSelect();
            return;
        }

        unitSelect.disabled = true;
        unitSelect.innerHTML = '<option value="">Loading...</option>';

        try {
            const response = await fetch(`/Clients/GetAvailableUnits?propertyId=${encodeURIComponent(propertyId)}`);

            if (!response.ok) {
                throw new Error('Failed to load units.');
            }

            const units = await response.json();

            unitSelect.innerHTML = defaultUnitOption;

            if (units.length === 0) {
                unitSelect.innerHTML += '<option value="" disabled>No available units</option>';
                unitSelect.disabled = true;
                return;
            }

            for (const unit of units) {
                const option = document.createElement('option');
                option.value = unit.id;
                option.textContent = `${unit.unitNumber} (Floor ${unit.floor}, ${unit.area} m²)`;
                unitSelect.appendChild(option);
            }

            unitSelect.disabled = false;
        } catch {
            resetUnitSelect();
            unitSelect.innerHTML = '<option value="">Failed to load units</option>';
        }
    });
})();
