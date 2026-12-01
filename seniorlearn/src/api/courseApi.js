// src/api/courseApi.js

import { apiRequest } from "./apiClient";

// Get all courses
export function getCourses() {
  return apiRequest("/courses");
}

// Get one course
export function getCourseById(id) {
  return apiRequest(`/courses/${id}`);
}

// Create a course
export function createCourse(courseData) {
  return apiRequest("/courses", {
    method: "POST",
    body: JSON.stringify(courseData),
  });
}

// Update a course
export function updateCourse(id, courseData) {
  return apiRequest(`/courses/${id}`, {
    method: "PUT",
    body: JSON.stringify(courseData),
  });
}

// Delete a course
export function deleteCourse(id) {
  return apiRequest(`/courses/${id}`, {
    method: "DELETE",
  });
}

// Generate classes from a course
export function generateClasses(id) {
  return apiRequest(`/courses/${id}/generateClasses`, {
    method: "POST",
  });
}