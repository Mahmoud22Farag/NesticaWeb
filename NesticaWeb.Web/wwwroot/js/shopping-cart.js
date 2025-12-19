class ShoppingCart {
    constructor() {
        this.initializeEvents();
        this.updateCartSummary();
    }

    initializeEvents() {
        // إضافة للسلة
        $(document).on('click', '.add-to-cart', this.addToCart.bind(this));

        // زيادة الكمية
        $(document).on('click', '.increase-quantity', this.increaseQuantity.bind(this));

        // تقليل الكمية
        $(document).on('click', '.decrease-quantity', this.decreaseQuantity.bind(this));

        // تغيير الكمية يدوياً
        $(document).on('change', '.cart-quantity', this.updateQuantity.bind(this));

        // إزالة من السلة
        $(document).on('click', '.remove-from-cart', this.removeFromCart.bind(this));

        // تفريغ السلة
        $(document).on('click', '.clear-cart', this.clearCart.bind(this));
    }

    async addToCart(e) {
        e.preventDefault();
        const button = $(e.target).closest('.add-to-cart');
        const productId = button.data('product-id');
        const quantity = $('#quantity') ? parseInt($('#quantity').val()) || 1 : 1;

        try {
            const response = await this.makeRequest('/Shop/AddToCart', 'POST', {
                productId: productId,
                quantity: quantity
            });

            if (response.success) {
                this.showAlert(response.message, 'success');
                this.updateCartSummary();

                // تحديث العداد في النافبار
                $('.cart-count').text(response.cartItemsCount);
            } else {
                this.showAlert(response.message, 'error');
            }
        } catch (error) {
            this.showAlert('حدث خطأ أثناء إضافة المنتج', 'error');
        }
    }

    async increaseQuantity(e) {
        e.preventDefault();
        const productId = $(e.target).closest('button').data('product-id');
        const input = $(`.cart-quantity[data-product-id="${productId}"]`);
        const currentValue = parseInt(input.val());
        const max = parseInt(input.attr('max'));

        if (currentValue < max) {
            input.val(currentValue + 1);
            await this.updateQuantityOnServer(productId, currentValue + 1);
        } else {
            this.showAlert('لا يمكن تجاوز الكمية المتاحة في المخزون', 'warning');
        }
    }

    async decreaseQuantity(e) {
        e.preventDefault();
        const productId = $(e.target).closest('button').data('product-id');
        const input = $(`.cart-quantity[data-product-id="${productId}"]`);
        const currentValue = parseInt(input.val());

        if (currentValue > 1) {
            input.val(currentValue - 1);
            await this.updateQuantityOnServer(productId, currentValue - 1);
        } else {
            // إذا كانت الكمية 1، إزالة المنتج
            await this.removeFromCartOnServer(productId);
        }
    }

    async updateQuantity(e) {
        const input = $(e.target);
        const productId = input.data('product-id');
        const quantity = parseInt(input.val());
        const max = parseInt(input.attr('max'));

        if (quantity < 1) {
            await this.removeFromCartOnServer(productId);
        } else if (quantity > max) {
            input.val(max);
            this.showAlert('لا يمكن تجاوز الكمية المتاحة في المخزون', 'warning');
            await this.updateQuantityOnServer(productId, max);
        } else {
            await this.updateQuantityOnServer(productId, quantity);
        }
    }

    async updateQuantityOnServer(productId, quantity) {
        try {
            const response = await this.makeRequest('/Shop/UpdateCartQuantity', 'POST', {
                productId: productId,
                quantity: quantity
            });

            if (response.success) {
                this.updateCartSummary();
                $('.cart-count').text(response.cartItemsCount);

                // تحديث الإجمالي في الصفحة
                $('.cart-total').text(response.cartTotal.toFixed(2));
            } else {
                this.showAlert(response.message, 'error');
            }
        } catch (error) {
            this.showAlert('حدث خطأ أثناء تحديث الكمية', 'error');
        }
    }

    async removeFromCart(e) {
        e.preventDefault();
        const productId = $(e.target).closest('button').data('product-id');
        await this.removeFromCartOnServer(productId);
    }

    async removeFromCartOnServer(productId) {
        if (!confirm('هل أنت متأكد من إزالة هذا المنتج من السلة؟')) {
            return;
        }

        try {
            const response = await this.makeRequest('/Shop/RemoveFromCart', 'POST', {
                productId: productId
            });

            if (response.success) {
                this.showAlert(response.message, 'success');
                this.updateCartSummary();
                $('.cart-count').text(response.cartItemsCount);

                // إزالة الصف من الجدول
                $(`[data-product-id="${productId}"]`).closest('tr').fadeOut(300, function () {
                    $(this).remove();
                    // إذا كانت السلة فارغة، إعادة تحميل الصفحة
                    if ($('.cart-quantity').length === 0) {
                        location.reload();
                    }
                });
            }
        } catch (error) {
            this.showAlert('حدث خطأ أثناء إزالة المنتج', 'error');
        }
    }

    async clearCart() {
        if (!confirm('هل أنت متأكد من تفريغ سلة التسوق بالكامل؟')) {
            return;
        }

        window.location.href = '/Shop/ClearCart';
    }

    async updateCartSummary() {
        try {
            const response = await this.makeRequest('/Shop/GetCartSummary', 'GET');

            if (response) {
                $('.cart-count').text(response.cartItemsCount);
                $('.cart-total').text(response.cartTotal.toFixed(2));
            }
        } catch (error) {
            console.error('Error updating cart summary:', error);
        }
    }

    async makeRequest(url, method, data = null) {
        const options = {
            method: method,
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            }
        };

        if (data && (method === 'POST' || method === 'PUT')) {
            options.body = JSON.stringify(data);
        }

        const response = await fetch(url, options);
        return await response.json();
    }

    showAlert(message, type) {
        const alertClass = type === 'success' ? 'alert-success' :
            type === 'error' ? 'alert-danger' : 'alert-warning';

        // إزالة التنبيهات القديمة
        $('.alert-dismissible').alert('close');

        const alertHtml = `
            <div class="alert ${alertClass} alert-dismissible fade show position-fixed" 
                 style="top: 20px; left: 50%; transform: translateX(-50%); z-index: 9999; min-width: 300px;">
                <div class="d-flex align-items-center">
                    <i class="fas ${type === 'success' ? 'fa-check-circle' : type === 'error' ? 'fa-exclamation-circle' : 'fa-exclamation-triangle'} me-2"></i>
                    <span>${message}</span>
                    <button type="button" class="btn-close ms-auto" data-bs-dismiss="alert"></button>
                </div>
            </div>
        `;

        $('body').append(alertHtml);

        setTimeout(() => {
            $('.alert-dismissible').alert('close');
        }, 4000);
    }
}

// Initialize shopping cart when document is ready
$(document).ready(function () {
    new ShoppingCart();
});