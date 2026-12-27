// @ts-check

(() => {
  const root = document.documentElement;
  const header = document.querySelector(".hs-header");
  const moveTopBtn = document.getElementById("hsMoveTop");
  const themeButtons = document.querySelectorAll("[data-hs-theme-toggle]");

  // --------------------------------------------------------------------------
  // Light / Dark theme toggle
  // --------------------------------------------------------------------------
  const syncThemeUI = () => {
    const isDark = root.getAttribute("data-theme") === "dark";
    themeButtons.forEach((btn) => {
      btn.setAttribute("aria-pressed", String(isDark));
      btn.setAttribute("aria-label", isDark ? "Switch to light theme" : "Switch to dark theme");
    });
  };

  syncThemeUI();

  themeButtons.forEach((btn) => {
    btn.addEventListener("click", () => {
      const next = root.getAttribute("data-theme") === "dark" ? "light" : "dark";
      root.setAttribute("data-theme", next);
      try {
        localStorage.setItem("hs-theme", next);
      } catch {
        // Storage may be unavailable in restricted contexts.
      }
      syncThemeUI();
    });
  });

  // --------------------------------------------------------------------------
  // Scroll behavior: header elevation & scroll-to-top button
  // --------------------------------------------------------------------------
  const onScroll = () => {
    const y = window.scrollY || document.documentElement.scrollTop || 0;
    if (header) {
      header.classList.toggle("is-scrolled", y > 24);
    }
    if (moveTopBtn) {
      moveTopBtn.hidden = y < 320;
    }
  };

  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  if (moveTopBtn) {
    moveTopBtn.addEventListener("click", () => {
      const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
      window.scrollTo({ top: 0, behavior: reducedMotion ? "auto" : "smooth" });
    });
  }

  // --------------------------------------------------------------------------
  // Signed-in account dropdown & mobile navigation drawer
  // --------------------------------------------------------------------------
  const accountContainer = document.getElementById("hsAccountMenu");
  const accountTrigger = document.getElementById("hsAccountTrigger");
  const accountDropdown = document.getElementById("hsAccountDropdown");

  const menuToggle = document.getElementById("hsMobileMenuToggle");
  const mobileDrawer = document.getElementById("hsMobileDrawer");

  const closeAccount = () => {
    if (!accountTrigger || !accountDropdown) {
      return;
    }
    accountTrigger.setAttribute("aria-expanded", "false");
    accountDropdown.hidden = true;
  };

  const setMobileMenu = (open) => {
    if (!menuToggle || !mobileDrawer) {
      return;
    }
    menuToggle.setAttribute("aria-expanded", String(open));
    mobileDrawer.hidden = !open;
  };

  if (accountTrigger && accountDropdown) {
    accountTrigger.addEventListener("click", () => {
      const expanded = accountTrigger.getAttribute("aria-expanded") === "true";
      accountTrigger.setAttribute("aria-expanded", String(!expanded));
      accountDropdown.hidden = expanded;
    });

    document.addEventListener("click", (event) => {
      if (accountContainer && event.target instanceof Node && !accountContainer.contains(event.target)) {
        closeAccount();
      }
    });
  }

  if (menuToggle && mobileDrawer) {
    menuToggle.addEventListener("click", () => {
      const isOpen = menuToggle.getAttribute("aria-expanded") === "true";
      setMobileMenu(!isOpen);
    });

    mobileDrawer.querySelectorAll("a").forEach((link) => {
      link.addEventListener("click", () => setMobileMenu(false));
    });

    window.addEventListener("resize", () => {
      if (window.innerWidth > 960) {
        setMobileMenu(false);
      }
    });
  }

  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
      closeAccount();
      setMobileMenu(false);
    }
  });

  // --------------------------------------------------------------------------
  // Client testimonials carousel
  // --------------------------------------------------------------------------
  document.querySelectorAll("[data-hs-carousel]").forEach((carousel) => {
    const slides = Array.from(carousel.querySelectorAll("[data-hs-slide]"));
    const dots = Array.from(carousel.querySelectorAll("[data-hs-dot]"));
    const prevBtn = carousel.querySelector("[data-hs-prev]");
    const nextBtn = carousel.querySelector("[data-hs-next]");

    if (slides.length <= 1) {
      return;
    }

    let activeIndex = 0;

    const goTo = (index) => {
      activeIndex = (index + slides.length) % slides.length;
      slides.forEach((slide, i) => {
        const isCurrent = i === activeIndex;
        slide.classList.toggle("is-active", isCurrent);
        slide.setAttribute("aria-hidden", String(!isCurrent));
        if (isCurrent) {
          slide.removeAttribute("hidden");
        } else {
          slide.setAttribute("hidden", "");
        }
      });
      dots.forEach((dot, i) => {
        const isCurrent = i === activeIndex;
        dot.classList.toggle("is-active", isCurrent);
        dot.setAttribute("aria-selected", String(isCurrent));
      });
    };

    dots.forEach((dot, i) => {
      dot.addEventListener("click", () => goTo(i));
    });

    if (prevBtn) {
      prevBtn.addEventListener("click", () => goTo(activeIndex - 1));
    }
    if (nextBtn) {
      nextBtn.addEventListener("click", () => goTo(activeIndex + 1));
    }
  });

  // --------------------------------------------------------------------------
  // Progressive-enhanced Favorites toggle (in-place, SignalR-safe delegation)
  // --------------------------------------------------------------------------
  const favToast = document.getElementById("hsFavToast");
  let toastTimer = 0;

  const showToast = (message, isError = false) => {
    if (!favToast) {
      return;
    }
    window.clearTimeout(toastTimer);
    favToast.textContent = message;
    favToast.classList.toggle("is-error", isError);
    favToast.hidden = false;
    toastTimer = window.setTimeout(() => {
      favToast.hidden = true;
    }, isError ? 4500 : 2600);
  };

  const syncFavoriteForm = (form, saved) => {
    const input = form.querySelector('input[name="isFavorite"]');
    if (input instanceof HTMLInputElement) {
      input.value = saved ? "true" : "false";
    }

    const button = form.querySelector('button[type="submit"]');
    if (!(button instanceof HTMLButtonElement)) {
      return;
    }

    const title = form.getAttribute("data-title") || "property";
    const showLabel = form.getAttribute("data-show-label") === "true";
    const labelText = saved ? "Saved" : "Save property";
    const ariaLabel = saved
      ? `Remove ${title} from saved properties`
      : `Save ${title} to saved properties`;

    button.setAttribute("aria-pressed", String(saved));
    button.setAttribute("aria-label", ariaLabel);
    if (!showLabel) {
      button.setAttribute("title", labelText);
      button.classList.toggle("is-saved", saved);
    } else {
      button.classList.toggle("hs-btn--saved", saved);
      button.classList.toggle("hs-btn--secondary", !saved);
    }

    const svg = button.querySelector("svg");
    if (svg) {
      svg.setAttribute("fill", saved ? "currentColor" : "none");
    }

    const labelSpan = button.querySelector("[data-hs-fav-label]");
    if (labelSpan) {
      labelSpan.textContent = labelText;
    }
  };

  const syncSavedCounts = (count) => {
    if (typeof count !== "number" || Number.isNaN(count)) {
      return;
    }
    document.querySelectorAll("[data-hs-saved-count]").forEach((badge) => {
      badge.textContent = String(count);
      if (count > 0) {
        badge.removeAttribute("hidden");
      } else {
        badge.setAttribute("hidden", "");
      }
    });
  };

  document.addEventListener("submit", async (event) => {
    const form = event.target;
    if (!(form instanceof HTMLFormElement) || !form.matches("form[data-hs-fav-form]")) {
      return;
    }

    event.preventDefault();
    const button = form.querySelector('button[type="submit"]');
    if (button instanceof HTMLButtonElement) {
      if (button.disabled) {
        return;
      }
      button.disabled = true;
    }

    try {
      const response = await fetch(form.action, {
        method: "POST",
        body: new FormData(form),
        headers: {
          "X-Requested-With": "XMLHttpRequest",
          Accept: "application/json"
        },
        credentials: "same-origin"
      });

      if (response.status === 401) {
        const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
        window.location.assign(`/Login?returnUrl=${returnUrl}`);
        return;
      }

      let payload = null;
      try {
        payload = await response.json();
      } catch {
        payload = null;
      }

      if (!response.ok) {
        showToast(payload?.error || "Could not update saved properties. Try again.", true);
        return;
      }

      const saved = Boolean(payload?.saved);
      const productId = form.getAttribute("data-product-id");

      if (productId) {
        document
          .querySelectorAll(`form[data-hs-fav-form][data-product-id="${CSS.escape(productId)}"]`)
          .forEach((matchingForm) => {
            if (matchingForm instanceof HTMLFormElement) {
              syncFavoriteForm(matchingForm, saved);
            }
          });
      } else {
        syncFavoriteForm(form, saved);
      }

      if (typeof payload?.count === "number") {
        syncSavedCounts(payload.count);
      }

      if (!saved && form.getAttribute("data-hs-remove-card") === "true") {
        const card = form.closest("[data-hs-saved-card]");
        const grid = form.closest("[data-hs-saved-grid]");
        if (card) {
          card.remove();
        }
        const remaining = grid ? grid.querySelectorAll("[data-hs-saved-card]").length : 0;
        document.querySelectorAll("[data-hs-saved-page-count]").forEach((el) => {
          el.textContent = String(remaining);
        });
        if (grid && remaining === 0) {
          window.location.reload();
          return;
        }
      }

      showToast(saved ? "Saved to your shortlist." : "Removed from saved properties.");
    } catch {
      showToast("Could not reach the server. Try again.", true);
    } finally {
      if (button instanceof HTMLButtonElement) {
        button.disabled = false;
      }
    }
  });
})();
