document.addEventListener("DOMContentLoaded", function () {
    const forms = document.querySelectorAll("form.ajax-add-to-cart-form");

    forms.forEach(form => {
        form.addEventListener("submit", function (e) {
            e.preventDefault(); // stop full page reload

            const url = form.action;
            const formData = new FormData(form);

            fetch(url, {
                method: "POST",
                body: formData
            })
                .then(response => response.json())
                .then(data => {
                    if (!data || !data.success) {
                        alert(data && data.message ? data.message : "Error adding to cart.");
                        return;
                    }

                    // 🛒 update the cart badge
                    const badge = document.getElementById("cartBadge");
                    if (badge) {
                        badge.textContent = data.cartCount;
                        badge.style.display = data.cartCount > 0 ? "inline-block" : "none";
                    }

                    // ✅ optional: little success alert
                    const container = document.getElementById("cartAlertContainer");
                    if (container) {
                        container.innerHTML = `
                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                ${data.message || "Item added to cart!"}
                                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
                            </div>`;
                    }

                    // ⚠️ show "Only X tickets left" if needed (already exists in your UI, but this is extra)
                    if (data.showWarning && typeof data.ticketsLeft !== "undefined") {
                        console.log("Only " + data.ticketsLeft + " tickets left for this event!");
                    }
                })
                .catch(err => {
                    console.error(err);
                    alert("There was a problem contacting the server.");
                });
        });
    });
});