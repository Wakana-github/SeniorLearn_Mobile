// src/api/classApi.js

import { apiRequest } from "./apiClient";

// Get all classes
export function getClasses() {
  return apiRequest("/classes");
}

// Get classes belonging to a course
export function getClassesByCourseId(courseId) {
  return apiRequest(`/classes/course/${courseId}`);
}

// Get one class
export function getClassById(id) {
  return apiRequest(`/classes/${id}`);
}

// Update a class
export function updateClass(id, classData) {
  return apiRequest(`/classes/${id}`, {
    method: "PUT",
    body: JSON.stringify(classData),
  });
}

// Delete a class
export function deleteClass(id) {
  return apiRequest(`/classes/${id}`, {
    method: "DELETE",
  });
}