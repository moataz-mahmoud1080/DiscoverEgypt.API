import { getPlaceById } from "./services/placesService.js";

// =================================
// 1. Get HTML Elements
// =================================

const detailsContainer = document.querySelector(".details-container");
const notFoundMessage = document.getElementById("notFoundMessage");


// =================================
// 2. Display Place Details
// =================================

async function displayPlaceDetails() {

    const urlParams = new URLSearchParams(window.location.search);

    const placeId = urlParams.get("id");

    const selectedPlace = await getPlaceById(placeId);


    // Check if Place Exists
    if (!selectedPlace) {

        notFoundMessage.style.display = "block";

        return;
    }


    // Display Place Image
    const placeImage = document.getElementById("placeImage");

    placeImage.src = selectedPlace.image;
    placeImage.alt = selectedPlace.name;


    // Display Place Information
    document.getElementById("placeName").textContent = selectedPlace.name;

    document.getElementById("placeCategory").textContent = selectedPlace.category;

    document.getElementById("placeDescription").textContent = selectedPlace.description;

    document.getElementById("placeLocation").textContent = selectedPlace.location;

    document.getElementById("placePeriod").textContent = selectedPlace.period;

    document.getElementById("placeBuilder").textContent = selectedPlace.builder;

    document.getElementById("placeSignificance").textContent = selectedPlace.significance;


    // Show Details Container
    detailsContainer.hidden = false;

}


// =================================
// 3. Initialize Page
// =================================

displayPlaceDetails();