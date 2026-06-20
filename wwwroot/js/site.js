// Site JavaScript - TH3 Store
document.addEventListener('DOMContentLoaded', function () {
    // Navbar scroll effect
    const navbar = document.querySelector('.navbar-custom');
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 50) {
                navbar.style.boxShadow = '0 8px 30px rgba(0, 0, 0, 0.25)';
                navbar.style.padding = '0.5rem 0';
            } else {
                navbar.style.boxShadow = '0 4px 30px rgba(0, 0, 0, 0.15)';
                navbar.style.padding = '0.75rem 0';
            }
        });
    }

    // Smooth hover effect on table rows
    const tableRows = document.querySelectorAll('.table-custom tbody tr');
    tableRows.forEach(function (row) {
        row.addEventListener('mouseenter', function () {
            this.style.transform = 'scale(1.005)';
        });
        row.addEventListener('mouseleave', function () {
            this.style.transform = 'scale(1)';
        });
    });

    // Active nav link highlight
    const currentPath = window.location.pathname.toLowerCase();
    const navLinks = document.querySelectorAll('.navbar-custom .nav-link');
    navLinks.forEach(function (link) {
        const href = link.getAttribute('href');
        if (href && currentPath === href.toLowerCase()) {
            link.classList.add('active');
        }
    });

    // Animate stat numbers
    const statNumbers = document.querySelectorAll('.stat-number');
    statNumbers.forEach(function (el) {
        const text = el.textContent.trim();
        const num = parseInt(text.replace(/[^0-9]/g, ''));
        if (!isNaN(num) && num > 0) {
            let current = 0;
            const increment = Math.max(1, Math.ceil(num / 30));
            const timer = setInterval(function () {
                current += increment;
                if (current >= num) {
                    current = num;
                    clearInterval(timer);
                }
                el.textContent = current.toLocaleString('vi-VN');
            }, 30);
        }
    });
});
