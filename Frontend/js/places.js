import { getAllPlaces } from "./services/placesService.js";

// =================================
// 1. Get HTML Elements
// =================================

const placesContainer = document.getElementById("placesContainer");
const searchInput = document.getElementById("searchInput");
const categoryFilter = document.getElementById("categoryFilter");
const noResults = document.getElementById("noResults");

let allPlaces = [];


// =================================
// 2. Display Places
// =================================

function displayPlaces(places) {

    placesContainer.innerHTML = "";

    places.forEach(function (place) {

        // Create Card
        const card = document.createElement("div");
        card.className = "place-card";
        card.dataset.category = place.category;

        // Create Image
        const image = document.createElement("img");
        image.src = place.image;
        image.alt = place.name;

        // Create Name
        const name = document.createElement("h3");
        name.textContent = place.name;

        // Create Description
        const description = document.createElement("p");
        description.textContent = place.description;

        // Create Details Link
        const detailsLink = document.createElement("a");
        detailsLink.href = `details.html?id=${place.id}`;
        detailsLink.className = "btn";
        detailsLink.textContent = "View Details";

        // Add Elements to Card
        card.appendChild(image);
        card.appendChild(name);
        card.appendChild(description);
        card.appendChild(detailsLink);

        // Add Card to Container
        placesContainer.appendChild(card);

    });

    // Show No Results Message
    noResults.style.display = places.length === 0 ? "block" : "none";
}


// =================================
// 3. Search and Filter
// =================================

function filterPlaces() {

    const searchValue = searchInput.value.toLowerCase().trim();
    const selectedCategory = categoryFilter.value;

    const filteredPlaces = allPlaces.filter(function (place) {

        const matchesSearch = place.name.toLowerCase().includes(searchValue);

        const matchesCategory =
            selectedCategory === "all" ||
            place.category === selectedCategory;

        return matchesSearch && matchesCategory;

    });

    displayPlaces(filteredPlaces);
}


// =================================
// 4. Load Places
// =================================

async function loadPlaces() {

    allPlaces = await getAllPlaces();

    displayPlaces(allPlaces);

}


// =================================
// 5. Event Listeners
// =================================

searchInput.addEventListener("input", filterPlaces);

categoryFilter.addEventListener("change", filterPlaces);


// =================================
// 6. Initialize Page
// =================================

loadPlaces();