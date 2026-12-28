// =================================
// 1. Get Slider Image
// =================================

const heroSliderImage = document.getElementById("heroSliderImage");
// =================================
// 2. Backend Base URL
// =================================

const API_BASE_URL = "https://localhost:7123";
// =================================
// 3. Home Page Image Slider
// =================================

if (heroSliderImage) {

    const sliderImages = [

        `${API_BASE_URL}/images/pyramids.jpg`,

        `${API_BASE_URL}/images/sphinx.jpg`,

        `${API_BASE_URL}/images/abu-simbel.jpg`,

        `${API_BASE_URL}/images/pyramids2.jpg`

    ];

    let currentImageIndex = 0;


    // Change Image Every 3 Seconds

    setInterval(function () {

        currentImageIndex++;

        if (currentImageIndex >= sliderImages.length) {

            currentImageIndex = 0;

        }

        // Hide Current Image

        heroSliderImage.style.opacity = "0";


        // Change Image

        setTimeout(function () {

            heroSliderImage.src = sliderImages[currentImageIndex];

            heroSliderImage.style.opacity = "1";

        }, 300);

    }, 3000);

}