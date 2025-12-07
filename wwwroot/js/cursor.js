
        // Global object to manage multiple carousels
        const carousels = {};
        
        // Product image sliders state (universal for all product cards)
        const ProductImagestates = {};
        const productImageIntervals = {};

        // Helper to get number of visible cards based on screen size
        function getVisibleCards() {
            if (window.innerWidth <= 480) return 1;
            if (window.innerWidth <= 768) return 2;
            return 3; 
        }


        // --- Core Functions for Product Image Slider ---

        function changeProductImage(cardId, imageIndex) {
            const card = document.querySelector(`[data-card-id="${cardId}"]`);
            if (!card) return; 

            const slider = card.querySelector('.product-images-slider');
            const images = slider.querySelectorAll('.product-image');
            const dots = card.querySelectorAll('.image-dot');

            // Ensure the index is within bounds
            imageIndex = (imageIndex + images.length) % images.length;
            
            ProductImagestates[cardId] = imageIndex;

            const offset = imageIndex * 100;
            slider.style.transform = `translateX(-${offset}%)`;

            dots.forEach((dot, idx) => {
                dot.classList.toggle('active', idx === imageIndex);
            });
        }

        function startProductImageRotation(cardId) {
            clearInterval(productImageIntervals[cardId]);

            productImageIntervals[cardId] = setInterval(() => {
                const card = document.querySelector(`[data-card-id="${cardId}"]`);
                if (!card) {
                    clearInterval(productImageIntervals[cardId]);
                    return;
                }
                const images = card.querySelectorAll('.product-image');
                if (images.length <= 1) return; 

                const currentImageIndex = ProductImagestates[cardId] || 0;
                const nextImageIndex = (currentImageIndex + 1) % images.length;
                changeProductImage(cardId, nextImageIndex);
            }, 3000); 
        }

        // Initialize all product image sliders on the page
function initProductImagesliders() {


            document.querySelectorAll('.product-card').forEach((card) => {
                const cardId = card.getAttribute('data-card-id');
                const dots = card.querySelectorAll('.image-dot');
                const images = card.querySelectorAll('.product-image');


                if (images.length > 1) {
                    ProductImagestates[cardId] = 0;

                    dots.forEach((dot, dotIndex) => {
                        dot.addEventListener('click', (e) => {
                            e.stopPropagation();
                            changeProductImage(cardId, dotIndex);
                            clearInterval(productImageIntervals[cardId]);
                            setTimeout(() => startProductImageRotation(cardId), 5000); 
                        });
                    });
                    startProductImageRotation(cardId);
                } else {
                    // Hide dots if there's only one image
                    dots.forEach(dot => dot.style.display = 'none');
                }
            });
        }

        // --- Reusable Carousel Logic ---

        function initializeCarousel(carouselName, trackId, indicatorsId) {
            const track = document.getElementById(trackId);
            const indicatorsContainer = document.getElementById(indicatorsId);
            const cards = track ? track.querySelectorAll('.product-card') : [];
            let currentIndex = 0;
            let autoPlayInterval;

            if (cards.length === 0 || !track) return;

            // Define the carousel instance functions
            const carousel = {
                move: function(direction) {
                    const totalPages = this.getTotalPages();
                    currentIndex += direction;

                    if (currentIndex < 0) {
                        currentIndex = totalPages - 1;
                    } else if (currentIndex >= totalPages) {
                        currentIndex = 0;
                    }
                    this.update();
                },

                goToPage: function(page) {
                    currentIndex = page;
                    this.update();
                },

                getTotalPages: function() {
                    const visibleCards = getVisibleCards();
                    return Math.ceil(cards.length / visibleCards);
                },

                createIndicators: function() {
                    if (!indicatorsContainer) return;
                    indicatorsContainer.innerHTML = '';
                    const totalPages = this.getTotalPages();
                    for (let i = 0; i < totalPages; i++) {
                        const indicator = document.createElement('div');
                        indicator.classList.add('indicator');
                        indicator.setAttribute('data-page', i);
                        if (i === currentIndex) {
                            indicator.classList.add('active');
                        }
                        indicator.addEventListener('click', () => this.goToPage(i));
                        indicatorsContainer.appendChild(indicator);
                    }
                    if (currentIndex >= totalPages) {
                        currentIndex = totalPages > 0 ? totalPages - 1 : 0;
                        this.update();
                    }
                },

                update: function() {
                    const visibleCards = getVisibleCards();
                    if (cards.length === 0) return;
                    
                    const cardWidth = cards[0].offsetWidth;
                    const gap = parseFloat(window.getComputedStyle(track).gap) || 30;

                    const offset = currentIndex * visibleCards * (cardWidth + gap); 
                    track.style.transform = `translateX(-${offset}px)`;

                    const indicators = indicatorsContainer ? indicatorsContainer.querySelectorAll('.indicator') : [];
                    indicators.forEach((ind, idx) => {
                        ind.classList.toggle('active', idx === currentIndex);
                    });
                    this.resetAutoPlay();
                },

                startAutoPlay: function() {
                    this.stopAutoPlay(); // Ensure any existing interval is cleared
                    autoPlayInterval = setInterval(() => {
                        this.move(1);
                    }, 5000);
                },
                
                stopAutoPlay: function() {
                    clearInterval(autoPlayInterval);
                },

                resetAutoPlay: function() {
                    this.stopAutoPlay();
                    this.startAutoPlay();
                }
            };

            // Set up event listeners for pause on hover
            track.closest('.carousel-container').addEventListener('mouseenter', () => {
                carousel.stopAutoPlay();
            });

            track.closest('.carousel-container').addEventListener('mouseleave', () => {
                carousel.startAutoPlay();
            });

            // Initial setup
            carousel.createIndicators();
            carousel.startAutoPlay();
            
            return carousel;
        }

        // --- Universal Product Functions ---

        // Toggle favorite
        function toggleFavorite(button, event) {
            event.stopPropagation();
            button.classList.toggle('active');
        }

        // Add to cart - UI/UX improvement with modern green feedback
        function addToCart(event) {
            event.stopPropagation();
            const button = event.target;
            const originalText = button.textContent;

            // Prevent rapid clicking while animation is running
            if (button.textContent === 'Added!') return;

            button.textContent = 'Added!';
            // Updated to a modern, vibrant green gradient for professional feedback
            button.style.background = 'linear-gradient(135deg, #10b981 0%, #16a34a 100%)'; 
            
            setTimeout(() => {
                button.textContent = originalText;
                // Clearing the style resets it to the CSS gradient for the button (the Indigo one)
                button.style.background = ''; 
            }, 2000);
        }

        // --- Initialization ---

        function initAll() {
            // 1. Initialize Product Image Sliders
            initProductImagesliders();
            
            // 2. Initialize Main Carousels
            carousels.featured = initializeCarousel('featured', 'featuredCarouselTrack', 'featuredIndicators');
            carousels.offers = initializeCarousel('offers', 'offersCarouselTrack', 'offersIndicators');
        }

        initAll();

        // Recalculate on window resize (must be outside the function to run globally)
        window.addEventListener('resize', () => {
            // Reinitialize both carousels for responsive updates
            if (carousels.featured) {
                carousels.featured.createIndicators();
                carousels.featured.goToPage(0);
            }
            if (carousels.offers) {
                carousels.offers.createIndicators();
                carousels.offers.goToPage(0);
            }
        });

