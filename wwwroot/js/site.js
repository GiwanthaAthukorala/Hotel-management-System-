// Global utility functions
const HotelManagement = {
  // Show notification
  showNotification: function (message, type = "success", duration = 3000) {
    const toastContainer =
      document.querySelector(".toast-container") || this.createToastContainer();
    const toastId = "toast-" + Date.now();

    const toast = document.createElement("div");
    toast.className = "toast fade-in";
    toast.id = toastId;
    toast.innerHTML = `
            <div class="toast-header">
                <i class="${this.getToastIcon(type)} me-2"></i>
                <strong class="me-auto">${this.getToastTitle(type)}</strong>
                <button type="button" class="btn-close btn-close-white" onclick="HotelManagement.removeToast('${toastId}')"></button>
            </div>
            <div class="toast-body">
                ${message}
            </div>
        `;

    toastContainer.appendChild(toast);

    // Auto remove after duration
    setTimeout(() => {
      this.removeToast(toastId);
    }, duration);
  },

  createToastContainer: function () {
    const container = document.createElement("div");
    container.className = "toast-container";
    document.body.appendChild(container);
    return container;
  },

  removeToast: function (id) {
    const toast = document.getElementById(id);
    if (toast) {
      toast.classList.add("fade-out");
      setTimeout(() => {
        if (toast.parentNode) {
          toast.parentNode.removeChild(toast);
        }
      }, 300);
    }
  },

  getToastIcon: function (type) {
    const icons = {
      success: "fas fa-check-circle",
      error: "fas fa-exclamation-circle",
      warning: "fas fa-exclamation-triangle",
      info: "fas fa-info-circle",
    };
    return icons[type] || icons.info;
  },

  getToastTitle: function (type) {
    const titles = {
      success: "Success",
      error: "Error",
      warning: "Warning",
      info: "Info",
    };
    return titles[type] || titles.info;
  },

  // Confirm dialog
  confirmDialog: function (options) {
    return new Promise((resolve) => {
      const modalId = "confirm-modal-" + Date.now();
      const modalHTML = `
                <div class="modal fade" id="${modalId}" tabindex="-1">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content">
                            <div class="modal-header bg-gradient-primary text-white">
                                <h5 class="modal-title">
                                    <i class="${
                                      options.icon || "fas fa-question-circle"
                                    } me-2"></i>
                                    ${options.title || "Confirm Action"}
                                </h5>
                                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                            </div>
                            <div class="modal-body">
                                ${options.message}
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                                    ${options.cancelText || "Cancel"}
                                </button>
                                <button type="button" class="btn btn-primary" id="${modalId}-confirm">
                                    ${options.confirmText || "Confirm"}
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            `;

      document.body.insertAdjacentHTML("beforeend", modalHTML);
      const modal = new bootstrap.Modal(document.getElementById(modalId));

      document.getElementById(`${modalId}-confirm`).onclick = () => {
        modal.hide();
        resolve(true);
      };

      document
        .getElementById(modalId)
        .addEventListener("hidden.bs.modal", () => {
          document.getElementById(modalId).remove();
          resolve(false);
        });

      modal.show();
    });
  },

  // Format currency
  formatCurrency: function (amount, currency = "USD") {
    return new Intl.NumberFormat("en-US", {
      style: "currency",
      currency: currency,
    }).format(amount);
  },

  // Format date
  formatDate: function (date, format = "medium") {
    const dateObj = new Date(date);
    const options = {
      short: { year: "numeric", month: "short", day: "numeric" },
      medium: { year: "numeric", month: "long", day: "numeric" },
      long: { weekday: "long", year: "numeric", month: "long", day: "numeric" },
    };

    return dateObj.toLocaleDateString(
      "en-US",
      options[format] || options.medium
    );
  },

  // Calculate days between dates
  calculateDays: function (startDate, endDate) {
    const start = new Date(startDate);
    const end = new Date(endDate);
    const diffTime = Math.abs(end - start);
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24));
  },

  // Debounce function
  debounce: function (func, wait) {
    let timeout;
    return function executedFunction(...args) {
      const later = () => {
        clearTimeout(timeout);
        func(...args);
      };
      clearTimeout(timeout);
      timeout = setTimeout(later, wait);
    };
  },

  // Throttle function
  throttle: function (func, limit) {
    let inThrottle;
    return function (...args) {
      if (!inThrottle) {
        func.apply(this, args);
        inThrottle = true;
        setTimeout(() => (inThrottle = false), limit);
      }
    };
  },

  // Local storage helpers
  setLocalStorage: function (key, value) {
    try {
      localStorage.setItem(key, JSON.stringify(value));
      return true;
    } catch (e) {
      console.error("Error saving to localStorage:", e);
      return false;
    }
  },

  getLocalStorage: function (key) {
    try {
      const item = localStorage.getItem(key);
      return item ? JSON.parse(item) : null;
    } catch (e) {
      console.error("Error reading from localStorage:", e);
      return null;
    }
  },

  // Generate unique ID
  generateId: function () {
    return Date.now().toString(36) + Math.random().toString(36).substr(2);
  },

  // Copy to clipboard
  copyToClipboard: function (text) {
    return navigator.clipboard
      .writeText(text)
      .then(() => this.showNotification("Copied to clipboard!", "success"))
      .catch(() => this.showNotification("Failed to copy", "error"));
  },

  // Validate email
  validateEmail: function (email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
  },

  // Validate phone
  validatePhone: function (phone) {
    const re = /^[\+]?[1-9][\d]{0,15}$/;
    return re.test(phone.replace(/[\s\-\(\)]/g, ""));
  },

  // Load data with loading state
  loadData: async function (url, options = {}) {
    const { showLoading = true, onSuccess, onError } = options;

    if (showLoading) {
      this.showLoading();
    }

    try {
      const response = await fetch(url, {
        headers: {
          Accept: "application/json",
          "Content-Type": "application/json",
        },
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const data = await response.json();

      if (onSuccess) {
        onSuccess(data);
      }

      return data;
    } catch (error) {
      console.error("Error loading data:", error);
      this.showNotification("Failed to load data. Please try again.", "error");

      if (onError) {
        onError(error);
      }

      throw error;
    } finally {
      if (showLoading) {
        this.hideLoading();
      }
    }
  },

  // Show loading overlay
  showLoading: function () {
    let overlay = document.getElementById("loading-overlay");
    if (!overlay) {
      overlay = document.createElement("div");
      overlay.id = "loading-overlay";
      overlay.className = "loading-overlay";
      overlay.innerHTML = `
                <div class="text-center">
                    <div class="loading-spinner mb-3"></div>
                    <p class="text-muted">Loading...</p>
                </div>
            `;
      document.body.appendChild(overlay);
    }
    overlay.style.display = "flex";
  },

  // Hide loading overlay
  hideLoading: function () {
    const overlay = document.getElementById("loading-overlay");
    if (overlay) {
      overlay.style.display = "none";
    }
  },

  // Initialize tooltips
  initTooltips: function () {
    const tooltipTriggerList = [].slice.call(
      document.querySelectorAll('[data-bs-toggle="tooltip"]')
    );
    tooltipTriggerList.map(function (tooltipTriggerEl) {
      return new bootstrap.Tooltip(tooltipTriggerEl);
    });
  },

  // Initialize popovers
  initPopovers: function () {
    const popoverTriggerList = [].slice.call(
      document.querySelectorAll('[data-bs-toggle="popover"]')
    );
    popoverTriggerList.map(function (popoverTriggerEl) {
      return new bootstrap.Popover(popoverTriggerEl);
    });
  },

  // Initialize form validation
  initFormValidation: function () {
    // Add Bootstrap validation styles
    document.addEventListener("DOMContentLoaded", function () {
      "use strict";

      // Fetch all the forms we want to apply custom Bootstrap validation styles to
      const forms = document.querySelectorAll(".needs-validation");

      // Loop over them and prevent submission
      Array.from(forms).forEach(function (form) {
        form.addEventListener(
          "submit",
          function (event) {
            if (!form.checkValidity()) {
              event.preventDefault();
              event.stopPropagation();
            }

            form.classList.add("was-validated");
          },
          false
        );
      });
    });
  },
};

// Initialize on page load
document.addEventListener("DOMContentLoaded", function () {
  HotelManagement.initTooltips();
  HotelManagement.initPopovers();
  HotelManagement.initFormValidation();

  // Add active class to current nav item
  const currentPage = window.location.pathname;
  const navLinks = document.querySelectorAll(".nav-link");

  navLinks.forEach((link) => {
    if (link.getAttribute("href") === currentPage) {
      link.classList.add("active");
    }
  });

  // Add animation to cards on scroll
  const observerOptions = {
    threshold: 0.1,
    rootMargin: "0px 0px -50px 0px",
  };

  const observer = new IntersectionObserver(function (entries) {
    entries.forEach((entry) => {
      if (entry.isIntersecting) {
        entry.target.classList.add("animated");
      }
    });
  }, observerOptions);

  // Observe all cards
  document
    .querySelectorAll(".card, .feature-card, .stat-card")
    .forEach((card) => {
      observer.observe(card);
    });
});
