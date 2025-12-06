// ==========================================
// AUTO-DISMISS ALERTS
// ==========================================
document.addEventListener('DOMContentLoaded', function() {
    // Auto-dismiss alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(alert => {
        setTimeout(() => {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 5000);
    });
});

// ==========================================
// SMOOTH SCROLL
// ==========================================
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            e.preventDefault();
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// ==========================================
// FORM VALIDATION
// ==========================================
const forms = document.querySelectorAll('.needs-validation');
forms.forEach(form => {
    form.addEventListener('submit', function(event) {
        if (!form.checkValidity()) {
            event.preventDefault();
            event.stopPropagation();
        }
        form.classList.add('was-validated');
    }, false);
});

// ==========================================
// QUANTITY INPUT VALIDATION
// ==========================================
document.querySelectorAll('input[type="number"]').forEach(input => {
    input.addEventListener('input', function() {
        const min = parseInt(this.getAttribute('min')) || 1;
        const max = parseInt(this.getAttribute('max')) || 999;
        let value = parseInt(this.value);

        if (value < min) this.value = min;
        if (value > max) this.value = max;
    });
});

// ==========================================
// SEARCH FILTER FUNCTIONALITY
// ==========================================
function filterEvents() {
    const searchInput = document.getElementById('searchInput');
    const categoryFilter = document.getElementById('categoryFilter');

    if (!searchInput || !categoryFilter) return;

    const searchTerm = searchInput.value.toLowerCase();
    const selectedCategory = categoryFilter.value;
    const eventCards = document.querySelectorAll('.event-card');

    eventCards.forEach(card => {
        const title = card.querySelector('.card-title').textContent.toLowerCase();
        const category = card.querySelector('.badge').textContent;

        const matchesSearch = title.includes(searchTerm);
        const matchesCategory = !selectedCategory || category === selectedCategory;

        card.closest('.col-md-6, .col-lg-4').style.display =
            matchesSearch && matchesCategory ? 'block' : 'none';
    });
}

// ==========================================
// CART QUANTITY UPDATE
// ==========================================
function updateCartTotal() {
    const quantityInputs = document.querySelectorAll('.cart-quantity');
    let total = 0;
    let totalTickets = 0;

    quantityInputs.forEach(input => {
        const quantity = parseInt(input.value) || 0;
        const price = parseFloat(input.dataset.price) || 0;
        total += quantity * price;
        totalTickets += quantity;
    });

    const totalElement = document.getElementById('cartTotal');
    const ticketCountElement = document.getElementById('ticketCount');

    if (totalElement) totalElement.textContent = `$${total.toFixed(2)}`;
    if (ticketCountElement) ticketCountElement.textContent = totalTickets;
}

// ==========================================
// CONFIRMATION DIALOGS
// ==========================================
function confirmDelete(itemName) {
    return confirm(`Are you sure you want to delete "${itemName}"? This action cannot be undone.`);
}

function confirmClearCart() {
    return confirm('Are you sure you want to clear your entire cart?');
}

// ==========================================
// LOADING SPINNER
// ==========================================
function showLoading() {
    const loader = document.getElementById('loadingSpinner');
    if (loader) loader.style.display = 'flex';
}

function hideLoading() {
    const loader = document.getElementById('loadingSpinner');
    if (loader) loader.style.display = 'none';
}

// ==========================================
// TOOLTIP INITIALIZATION (Bootstrap)
// ==========================================
const tooltipTriggerList = document.querySelectorAll('[data-bs-toggle="tooltip"]');
const tooltipList = [...tooltipTriggerList].map(tooltipTriggerEl =>
    new bootstrap.Tooltip(tooltipTriggerEl)
);

// ==========================================
// PRINT FUNCTIONALITY
// ==========================================
function printConfirmation() {
    window.print();
}

// ==========================================
// ADD TO CART ANIMATION
// ==========================================
function animateAddToCart(button) {
    const originalText = button.innerHTML;
    button.innerHTML = '<i class="bi bi-check"></i> Added!';
    button.classList.remove('btn-success');
    button.classList.add('btn-outline-success');
    button.disabled = true;

    setTimeout(() => {
        button.innerHTML = originalText;
        button.classList.remove('btn-outline-success');
        button.classList.add('btn-success');
        button.disabled = false;
    }, 2000);
}

// ==========================================
// SCROLL TO TOP BUTTON
// ==========================================
const scrollToTopBtn = document.getElementById('scrollToTop');

if (scrollToTopBtn) {
    window.addEventListener('scroll', () => {
        if (window.pageYOffset > 300) {
            scrollToTopBtn.style.display = 'block';
        } else {
            scrollToTopBtn.style.display = 'none';
        }
    });

    scrollToTopBtn.addEventListener('click', () => {
        window.scrollTo({
            top: 0,
            behavior: 'smooth'
        });
    });
}

// ==========================================
// REAL-TIME PRICE CALCULATOR
// ==========================================
function calculateTotal(pricePerTicket) {
    const quantityInput = document.getElementById('quantitySelect') ||
        document.getElementById('quantityInput');
    const totalDisplay = document.getElementById('totalPrice') ||
        document.getElementById('totalCost');

    if (quantityInput && totalDisplay) {
        const quantity = parseInt(quantityInput.value) || 1;
        const total = (quantity * pricePerTicket).toFixed(2);
        totalDisplay.textContent = total;
    }
}

// ==========================================
// SESSION TIMEOUT WARNING
// ==========================================
let sessionTimeout;
function resetSessionTimer() {
    clearTimeout(sessionTimeout);
    sessionTimeout = setTimeout(() => {
        alert('Your session is about to expire. Please complete your purchase soon.');
    }, 25 * 60 * 1000); // 25 minutes (session expires at 30)
}

// Reset timer on any user activity
document.addEventListener('click', resetSessionTimer);
document.addEventListener('keypress', resetSessionTimer);
resetSessionTimer();

// ==========================================
// EXPORT FUNCTIONS FOR INLINE USE
// ==========================================
window.confirmDelete = confirmDelete;
window.confirmClearCart = confirmClearCart;
window.calculateTotal = calculateTotal;
window.printConfirmation = printConfirmation;
window.animateAddToCart = animateAddToCart;