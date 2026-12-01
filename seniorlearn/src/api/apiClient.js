/ src/api/apiClient.js

// connect Android Emulator through API
const API_BASE_URL = "http://10.0.2.2:5033/api";

export async function apiRequest(endpoint, options = {}) {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...options.headers,
    },
  });

    const responseText = await response.text();

  let data = null;

  if (responseText) {
    try {
      data = JSON.parse(responseText);
    } catch {
      data = responseText;
    }
  }

  if (!response.ok) {
    const message =
      typeof data === "string"
        ? data
        : data?.message ||
          data?.title ||
          `Request failed. Status code: ${response.status}`;

    throw new Error(message);
  }

  return data;
}