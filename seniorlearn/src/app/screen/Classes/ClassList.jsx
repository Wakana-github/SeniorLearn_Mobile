import React, { useEffect, useState } from "react";
import {
  View,
  Text,
  FlatList,
  Button,
  StyleSheet,
  ActivityIndicator,
  Alert,
} from "react-native";

import {
  getClassesByCourseId,
  deleteClass,
} from "../../../classApi";

import ClassFormScreen from "./ClassFormScreen";

function getId(item) {
  return item.id || item._id?.$oid || item._id;
}

const statusNames = [
  "Draft",
  "Scheduled",
  "Closed",
  "Completed",
  "Cancelled",
];

export default function ClassListScreen({ course, onBack }) {
  const [classes, setClasses] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [editingClass, setEditingClass] = useState(null);

  async function loadClasses() {
    try {
      setLoading(true);
      setError("");

      const data = await getClassesByCourseId(getId(course));
      setClasses(Array.isArray(data) ? data : []);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadClasses();
  }, [course]);

  async function handleDelete(item) {
    Alert.alert(
      "Delete Class",
      "Are you sure you want to delete this class?",
      [
        { text: "Cancel", style: "cancel" },
        {
          text: "Delete",
          style: "destructive",
          onPress: async () => {
            try {
              await deleteClass(getId(item));
              await loadClasses();
            } catch (err) {
              Alert.alert("Error", err.message);
            }
          },
        },
      ]
    );
  }

  if (editingClass) {
    return (
      <ClassFormScreen
        classItem={editingClass}
        onCancel={() => setEditingClass(null)}
        onSaved={async () => {
          setEditingClass(null);
          await loadClasses();
        }}
      />
    );
  }

  return (
    <View style={styles.container}>
      <Button title="Back to Courses" onPress={onBack} />

      <Text style={styles.heading}>Classes</Text>
      <Text style={styles.courseTitle}>{course.title}</Text>

      {loading && <ActivityIndicator size="large" />}

      {error !== "" && (
        <Text style={styles.error}>Error: {error}</Text>
      )}

      <FlatList
        data={classes}
        keyExtractor={(item, index) =>
          String(getId(item) || index)
        }
        onRefresh={loadClasses}
        refreshing={loading}
        ListEmptyComponent={
          !loading ? (
            <Text style={styles.empty}>
              No classes found. Generate classes from the course first.
            </Text>
          ) : null
        }
        renderItem={({ item }) => (
          <View style={styles.card}>
            <Text style={styles.title}>{item.title}</Text>
            <Text>{item.description}</Text>
            <Text>Date: {String(item.date || "")}</Text>
            <Text>Start time: {String(item.startTime || "")}</Text>
            <Text>
              Status: {statusNames[item.status] || "Unknown"}
            </Text>

            {item.sequence != null && (
              <Text>Sequence: {item.sequence}</Text>
            )}

            <View style={styles.actions}>
              <Button
                title="Edit"
                onPress={() => setEditingClass(item)}
              />
              <Button
                title="Delete"
                color="red"
                onPress={() => handleDelete(item)}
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
    marginTop: 20,
    marginBottom: 5,
  },
  courseTitle: {
    fontSize: 17,
    marginBottom: 15,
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