// =================================
// 1. Places Data
// =================================

const places = {

    1: {
        name: "Pyramids of Giza",
        category: "Pyramids",
        image: "images/pyramids.jpg",

        description: "The Pyramids of Giza are among the most famous ancient monuments in the world. They were built during the Old Kingdom as royal tombs for the Egyptian pharaohs.",

        location: "Giza, Egypt",

        period: "Old Kingdom - Fourth Dynasty",

        builder: "Pharaohs Khufu, Khafre, and Menkaure",

        significance: "The pyramids demonstrate the remarkable engineering, architectural, and organizational skills of ancient Egyptians. The Great Pyramid of Khufu is the only surviving Wonder of the Ancient World."
    },

    2: {
        name: "Great Sphinx",
        category: "Monuments",
        image: "images/sphinx.jpg",

        description: "The Great Sphinx is a massive limestone statue with the body of a lion and the head of a human. It stands on the Giza Plateau near the pyramids.",

        location: "Giza Plateau, Giza, Egypt",

        period: "Old Kingdom - Fourth Dynasty",

        builder: "Commonly attributed to Pharaoh Khafre",

        significance: "The Great Sphinx is one of the most recognizable symbols of ancient Egypt. It represents the combination of human intelligence and the strength of a lion."
    },

    3: {
        name: "Abu Simbel",
        category: "Temples",
        image: "images/abu-simbel.jpg",

        description: "Abu Simbel is an ancient temple complex famous for its enormous rock-cut statues. It was built during the reign of Pharaoh Ramses II.",

        location: "Aswan Governorate, Southern Egypt",

        period: "New Kingdom - Nineteenth Dynasty",

        builder: "Pharaoh Ramses II",

        significance: "The temples demonstrate the power and achievements of Ramses II. They were also relocated in an international preservation project to protect them from the rising waters of Lake Nasser."
    }

};


// =================================
// 2. Places Search and Filter
// =================================

// Get Search Input
const searchInput = document.getElementById("searchInput");

// Get Category Filter
const categoryFilter = document.getElementById("categoryFilter");

// Get All Place Cards
const placeCards = document.querySelectorAll(".all-places .place-card");

// Get No Results Message
const noResults = document.getElementById("noResults");


// Filter Places Function
function filterPlaces() {

    const searchValue = searchInput.value.toLowerCase();

    const selectedCategory = categoryFilter.value;

    placeCards.forEach(function (card) {

        const placeName = card.querySelector("h3").textContent.toLowerCase();

        const placeCategory = card.dataset.category;

        const matchesSearch = placeName.includes(searchValue);

        const matchesCategory =
            selectedCategory === "all" ||
            placeCategory === selectedCategory;

        if (matchesSearch && matchesCategory) {

            card.style.display = "block";

        } else {

            card.style.display = "none";

        }

    });


    // Check If There Are Results
    const hasResults = Array.from(placeCards).some(function (card) {

        return card.style.display !== "none";

    });


    // Show or Hide No Results Message
    if (noResults) {
        noResults.style.display = hasResults ? "none" : "block";
    }

}


// Check if Search Elements Exist
if (searchInput && categoryFilter) {

    searchInput.addEventListener("input", filterPlaces);

    categoryFilter.addEventListener("change", filterPlaces);

}


// =================================
// 3. Place Details Page
// =================================

const detailsContainer = document.querySelector(".details-container");

const notFoundMessage = document.getElementById("notFoundMessage");


// Check if we are on Details Page
if (detailsContainer && notFoundMessage) {

    // Get Place ID from URL
    const urlParams = new URLSearchParams(window.location.search);

    const placeId = urlParams.get("id");

    // Get Selected Place
    const selectedPlace = places[placeId];


    // Display Place Details
    if (selectedPlace) {

        document.getElementById("placeImage").src = selectedPlace.image;

        document.getElementById("placeName").textContent = selectedPlace.name;

        document.getElementById("placeCategory").textContent = selectedPlace.category;

        document.getElementById("placeDescription").textContent = selectedPlace.description;

        document.getElementById("placeLocation").textContent = selectedPlace.location;

        document.getElementById("placePeriod").textContent = selectedPlace.period;

        document.getElementById("placeBuilder").textContent = selectedPlace.builder;

        document.getElementById("placeSignificance").textContent = selectedPlace.significance;

    } else {

        detailsContainer.style.display = "none";

        notFoundMessage.style.display = "block";

    }

}


// =================================
// 4. Home Page Image Slider
// =================================

const heroSliderImage = document.getElementById("heroSliderImage");

if (heroSliderImage) {

    const sliderImages = [
        "images/pyramids.jpg",
        "images/sphinx.jpg",
        "images/abu-simbel.jpg",
        "images/pyramids2.jpg"
    ];

    let currentImageIndex = 0;

    setInterval(function () {

        currentImageIndex++;

        if (currentImageIndex >= sliderImages.length) {

            currentImageIndex = 0;

        }

        heroSliderImage.style.opacity = "0";

        setTimeout(function () {

            heroSliderImage.src = sliderImages[currentImageIndex];

            heroSliderImage.style.opacity = "1";

        }, 300);

    }, 3000);

}