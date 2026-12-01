import React, { useEffect, useState } from "react";
import {
  View,
  Text,
  FlatList,
  Button,
  TouchableOpacity,
  StyleSheet,
  ActivityIndicator,
  Alert,
} from "react-native";

import {
  getCourses,
  deleteCourse,
  generateClasses,
} from "../../../api/classApi";

import CourseFormScreen from "./CreateCourse";
import ClassListScreen from "./ClassListScreen";

function getId(item) {
  return item.id || item._id?.$oid || item._id;
}

export default function CourseListScreen() {
  const [courses, setCourses] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const [showForm, setShowForm] = useState(false);
  const [editingCourse, setEditingCourse] = useState(null);
  const [selectedCourse, setSelectedCourse] = useState(null);

  async function loadCourses() {
    try {
      setLoading(true);
      setError("");

      const data = await getCourses();
      setCourses(Array.isArray(data) ? data : []);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadCourses();
  }, []);

  function openCreateForm() {
    setEditingCourse(null);
    setShowForm(true);
  }

  function openEditForm(course) {
    setEditingCourse(course);
    setShowForm(true);
  }

  async function handleDelete(course) {
    Alert.alert(
      "Delete Course",
      `Are you sure you want to delete "${course.title}"?`,
      [
        { text: "Cancel", style: "cancel" },
        {
          text: "Delete",
          style: "destructive",
          onPress: async () => {
            try {
              await deleteCourse(getId(course));
              await loadCourses();
            } catch (err) {
              Alert.alert("Error", err.message);
            }
          },
        },
      ]
    );
  }

  async function handleGenerate(course) {
    try {
      const result = await generateClasses(getId(course));

      Alert.alert(
        "Success",
        Array.isArray(result)
          ? `${result.length} classes generated successfully.`
          : "Classes generated successfully."
      );
    } catch (err) {
      Alert.alert("Could not generate classes", err.message);
    }
  }

  if (selectedCourse) {
    return (
      <ClassListScreen
        course={selectedCourse}
        onBack={() => setSelectedCourse(null)}
      />
    );
  }

  if (showForm) {
    return (
      <CourseFormScreen
        course={editingCourse}
        onCancel={() => setShowForm(false)}
        onSaved={async () => {
          setShowForm(false);
          await loadCourses();
        }}
      />
    );
  }

  return (
    <View style={styles.container}>
      <Text style={styles.heading}>SeniorLearn Courses</Text>

      <Button title="Create New Course" onPress={openCreateForm} />

      {loading && <ActivityIndicator size="large" />}

      {error !== "" && (
        <Text style={styles.error}>Error: {error}</Text>
      )}

      <FlatList
        data={courses}
        keyExtractor={(item, index) =>
          String(getId(item) || index)
        }
        onRefresh={loadCourses}
        refreshing={loading}
        ListEmptyComponent={
          !loading ? (
            <Text style={styles.empty}>
              No courses found.
            </Text>
          ) : null
        }
        renderItem={({ item }) => (
          <View style={styles.card}>
            <Text style={styles.title}>{item.title}</Text>
            <Text>{item.description}</Text>
            <Text>
              Course type:{" "}
              {item.courseType === 1 ? "Series" : "Single"}
            </Text>
            <Text>
              Start date: {String(item.startDate || "")}
            </Text>

            <View style={styles.actions}>
              <Button
                title="Edit"
                onPress={() => openEditForm(item)}
              />
              <Button
                title="Delete"
                color="red"
                onPress={() => handleDelete(item)}
              />
            </View>

            <View style={styles.actions}>
              <Button
                title="Generate Classes"
                onPress={() => handleGenerate(item)}
              />
              <Button
                title="View Classes"
                onPress={() => setSelectedCourse(item)}
              />
            </View>
          </View>
        )}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 20,
    paddingTop: 50,
    backgroundColor: "#f5f5f5",
  },
  heading: {
    fontSize: 24,
    fontWeight: "bold",
    marginBottom: 20,
  },
  card: {
    backgroundColor: "white",
    padding: 15,
    marginVertical: 8,
    borderRadius: 8,
  },
  title: {
    fontSize: 18,
    fontWeight: "bold",
    marginBottom: 8,
  },
  actions: {
    flexDirection: "row",
    justifyContent: "space-around",
    marginTop: 12,
  },
  error: {
    color: "red",
    marginVertical: 10,
  },
  empty: {
    textAlign: "center",
    marginTop: 30,
  },
});