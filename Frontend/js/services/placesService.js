// =================================
// 1. API Configuration
// =================================

const API_BASE_URL = "https://localhost:7123";
const PLACES_API = `${API_BASE_URL}/api/Places`;


// =================================
// 2. Get All Places
// =================================

export async function getAllPlaces() {

    const response = await fetch(PLACES_API);

    if (!response.ok) {
        throw new Error("Failed to fetch places");
    }

    const places = await response.json();

    return places.map(place => ({
        ...place,
        image: getImageUrl(place.image)
    }));
}


// =================================
// 3. Get Place By ID
// =================================

export async function getPlaceById(id) {

    const response = await fetch(`${PLACES_API}/${id}`);

    if (response.status === 404) {
        return null;
    }

    if (!response.ok) {
        throw new Error("Failed to fetch place details");
    }

    const place = await response.json();

    return {
        ...place,
        image: getImageUrl(place.image)
    };
}


// =================================
// 4. Get Image URL
// =================================

function getImageUrl(imagePath) {

    if (!imagePath) return "";

    if (imagePath.startsWith("http")) {
        return imagePath;
    }

    return `${API_BASE_URL}/${imagePath.replace(/^\/+/, "")}`;
}