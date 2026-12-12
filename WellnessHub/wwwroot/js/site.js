// Script-uri UI Wellness Hub: tema Light/Dark, animatii si cautare alimente
document.addEventListener("DOMContentLoaded", async () => {
    const syncThemeIcon = () => {
        const icon = document.getElementById("themeIcon");
        if (!icon) return;
        const isDark = document.documentElement.getAttribute("data-bs-theme") === "dark";
        icon.className = isDark ? "bi bi-sun-fill" : "bi bi-moon-stars";
    };
    syncThemeIcon();

    document.getElementById("themeToggle")?.addEventListener("click", () => {
        const current = document.documentElement.getAttribute("data-bs-theme") === "dark" ? "dark" : "light";
        const next = current === "dark" ? "light" : "dark";
        document.documentElement.setAttribute("data-bs-theme", next);
        localStorage.setItem("wh-theme", next);
        syncThemeIcon();
    });

    document.querySelectorAll(".alert-auto-dismiss").forEach(el => {
        setTimeout(() => {
            el.classList.remove("show");
            setTimeout(() => el.remove(), 200);
        }, 5000);
    });

    const reduced = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    if (!reduced) {
        try {
            const { animate, stagger } = await import("https://cdn.jsdelivr.net/npm/motion@latest/+esm");

            const hero = document.querySelector(".wh-hero");
            if (hero) {
                animate(hero, { opacity: [0, 1], y: [12, 0] }, { duration: 0.45, ease: [0.22, 1, 0.36, 1] });
            }

            const cards = document.querySelectorAll("main .wh-card");
            if (cards.length > 0) {
                animate(cards, { opacity: [0, 1], y: [14, 0] }, {
                    delay: stagger(0.05),
                    duration: 0.4,
                    ease: [0.22, 1, 0.36, 1]
                });
            }

            document.querySelectorAll("[data-ring-target]").forEach(circle => {
                const targetOffset = parseFloat(circle.dataset.ringTarget);
                const circumference = parseFloat(circle.dataset.ringCircumference);
                animate(circle, { strokeDashoffset: [circumference, targetOffset] }, {
                    duration: 0.85,
                    ease: [0.22, 1, 0.36, 1]
                });
            });

            document.querySelectorAll("[data-count-to]").forEach(el => {
                const target = parseFloat(el.dataset.countTo);
                if (Number.isNaN(target)) return;
                animate(0, target, {
                    duration: 0.7,
                    ease: "easeOut",
                    onUpdate: latest => { el.textContent = Math.round(latest).toString(); }
                });
            });
        } catch {
            // Daca lipseste conexiunea la internet, elementele raman vizibile fara animatie
        }
    }
});

if (window.Chart) {
    const isDark = document.documentElement.getAttribute("data-bs-theme") === "dark";
    Chart.defaults.color = isDark ? "#a1a1aa" : "#52525b";
    Chart.defaults.borderColor = isDark ? "rgba(255,255,255,0.07)" : "rgba(0,0,0,0.06)";
    Chart.defaults.font.family = "'Inter', 'Segoe UI', system-ui, sans-serif";
    Chart.defaults.plugins.tooltip.backgroundColor = "#18181b";
    Chart.defaults.plugins.tooltip.borderColor = "rgba(255,255,255,0.12)";
    Chart.defaults.plugins.tooltip.borderWidth = 1;
    Chart.defaults.plugins.tooltip.padding = 10;
    Chart.defaults.plugins.tooltip.cornerRadius = 8;
}

window.WellnessHub = {
    initFoodPicker(modalSelector) {
        const modal = document.querySelector(modalSelector);
        if (!modal) return;
        const searchInput = modal.querySelector("[data-food-search]");
        const resultsBox = modal.querySelector("[data-food-results]");
        const foodIdInput = modal.querySelector("[data-food-id]");
        const gramsInput = modal.querySelector("[data-food-grams]");
        const previewBox = modal.querySelector("[data-food-preview]");
        const servingBtn = modal.querySelector("[data-food-serving]");
        let selectedFood = null;
        let timer = null;

        const updatePreview = () => {
            if (!selectedFood || !previewBox) return;
            const g = parseFloat(gramsInput.value) || 0;
            const f = g / 100;
            previewBox.classList.remove("d-none");
            previewBox.innerHTML =
                `<strong>${selectedFood.name}</strong> (${g}g) &rarr; ` +
                `<span class="badge bg-success">${Math.round(selectedFood.calories * f)} kcal</span> · ` +
                `P: ${(selectedFood.protein * f).toFixed(1)}g · ` +
                `C: ${(selectedFood.carbs * f).toFixed(1)}g · ` +
                `G: ${(selectedFood.fat * f).toFixed(1)}g`;
        };

        const selectFood = (food) => {
            selectedFood = food;
            foodIdInput.value = food.id;
            searchInput.value = food.name;
            resultsBox.classList.add("d-none");
            if (servingBtn) {
                if (food.servingGrams) {
                    servingBtn.classList.remove("d-none");
                    servingBtn.textContent = `${food.servingName || "1 porție"} (${food.servingGrams}g)`;
                    servingBtn.onclick = () => { gramsInput.value = food.servingGrams; updatePreview(); };
                } else {
                    servingBtn.classList.add("d-none");
                }
            }
            updatePreview();
        };

        const form = modal.querySelector("form[action*='AddMeal']");
        form?.addEventListener("submit", e => {
            if (!foodIdInput.value) {
                e.preventDefault();
                if (previewBox) {
                    previewBox.className = "alert alert-danger py-2 small";
                    previewBox.textContent = "Selectați un aliment din lista de sugestii sau din cele frecvente.";
                }
                searchInput?.focus();
            }
        });

        searchInput?.addEventListener("input", () => {
            foodIdInput.value = "";
            clearTimeout(timer);
            const q = searchInput.value.trim();
            if (q.length < 1) {
                resultsBox.classList.add("d-none");
                return;
            }
            timer = setTimeout(async () => {
                const res = await fetch(`/Catalog/QuickSearch?q=${encodeURIComponent(q)}`);
                if (!res.ok) return;
                const items = await res.json();
                if (items.length === 0) {
                    resultsBox.innerHTML = `<div class="p-2 text-muted small">Niciun aliment găsit. Poți folosi „Adăugare manuală”.</div>`;
                } else {
                    resultsBox.innerHTML = "";
                    items.forEach(item => {
                        const btn = document.createElement("button");
                        btn.type = "button";
                        btn.className = "wh-autocomplete-item d-flex justify-content-between align-items-center";
                        btn.innerHTML = `<div><div class="fw-semibold">${item.name}</div><div class="text-muted small">${item.category} · P:${item.protein}g C:${item.carbs}g G:${item.fat}g</div></div>` +
                                        `<span class="badge bg-body-secondary text-body border">${item.calories} kcal/100g</span>`;
                        btn.onclick = () => selectFood(item);
                        resultsBox.appendChild(btn);
                    });
                }
                resultsBox.classList.remove("d-none");
            }, 180);
        });

        document.addEventListener("keydown", e => {
            if (e.key === "Escape") resultsBox?.classList.add("d-none");
        });
        document.addEventListener("click", e => {
            if (!modal.contains(e.target) || (!searchInput?.contains(e.target) && !resultsBox?.contains(e.target))) {
                resultsBox?.classList.add("d-none");
            }
        });

        gramsInput?.addEventListener("input", updatePreview);

        modal.querySelectorAll("[data-quick-food]").forEach(btn => {
            btn.addEventListener("click", () => {
                selectFood({
                    id: btn.dataset.id,
                    name: btn.dataset.name,
                    calories: parseFloat(btn.dataset.calories),
                    protein: parseFloat(btn.dataset.protein),
                    carbs: parseFloat(btn.dataset.carbs),
                    fat: parseFloat(btn.dataset.fat),
                    servingGrams: btn.dataset.serving ? parseFloat(btn.dataset.serving) : null,
                    servingName: btn.dataset.servingName || null
                });
            });
        });

        return { selectFood };
    }
};
