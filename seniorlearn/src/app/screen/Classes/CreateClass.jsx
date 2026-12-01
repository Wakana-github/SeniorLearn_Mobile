import React, { useState } from "react";
import {
  View,
  Text,
  TextInput,
  Button,
  ScrollView,
  StyleSheet,
  Alert,
} from "react-native";

import { updateClass } from "../api/classApi";

function getId(item) {
  return item.id || item._id?.$oid || item._id;
}

export default function ClassFormScreen({
  classItem,
  onCancel,
  onSaved,
}) {
  const [title, setTitle] = useState(classItem.title || "");
  const [description, setDescription] = useState(
    classItem.description || ""
  );
  const [date, setDate] = useState(classItem.date || "");
  const [startTime, setStartTime] = useState(
    classItem.startTime || "10:00:00"
  );
  const [duration, setDuration] = useState(
    String(classItem.durationInMinutes ?? 60)
  );
  const [status, setStatus] = useState(
    classItem.status ?? 0
  );
  const [saving, setSaving] = useState(false);

  async function handleSave() {
    if (!title.trim() || !description.trim()) {
      Alert.alert("Validation", "Please enter a title and description.");
      return;
    }

    if (!/^\d{4}-\d{2}-\d{2}$/.test(date)) {
      Alert.alert(
        "Validation",
        "Please enter the date in YYYY-MM-DD format."
      );
      return;
    }

    if (
      !Number.isFinite(Number(duration)) ||
      Number(duration) <= 0
    ) {
      Alert.alert(
        "Validation",
        "Duration must be a positive number."
      );
      return;
    }

    const classData = {
      title: title.trim(),
      description: description.trim(),
      date,
      startTime,
      durationInMinutes: Number(duration),
      status: Number(status),
    };

    try {
      setSaving(true);

      await updateClass(getId(classItem), classData);

      Alert.alert("Success", "Class updated successfully.");
      onSaved();
    } catch (err) {
      Alert.alert("Could not update class", err.message);
    } finally {
      setSaving(false);
    }
  }

  function OptionButton({ label, value }) {
    return (
      <View style={{ marginRight: 8, marginBottom: 8 }}>
        <Button
          title={`${status === value ? "✓ " : ""}${label}`}
          color={status === value ? "#1769aa" : "#777"}
          onPress={() => setStatus(value)}
        />
      </View>
    );
  }

  return (
    <ScrollView style={styles.container}>
      <Text style={styles.heading}>Edit Class</Text>

      <Text>Title</Text>
      <TextInput
        style={styles.input}
        value={title}
        onChangeText={setTitle}
      />

      <Text>Description</Text>
      <TextInput
        style={[styles.input, styles.multiline]}
        value={description}
        onChangeText={setDescription}
        multiline
      />

      <Text>Date (YYYY-MM-DD)</Text>
      <TextInput
        style={styles.input}
        value={date}
        onChangeText={setDate}
      />

      <Text>Start Time (HH:mm:ss)</Text>
      <TextInput
        style={styles.input}
        value={startTime}
        onChangeText={setStartTime}
      />

      <Text>Duration (minutes)</Text>
      <TextInput
        style={styles.input}
        value={duration}
        onChangeText={setDuration}
        keyboardType="numeric"
      />

      <Text>Status</Text>
      <View style={styles.options}>
        <OptionButton label="Draft" value={0} />
        <OptionButton label="Scheduled" value={1} />
        <OptionButton label="Closed" value={2} />
        <OptionButton label="Completed" value={3} />
        <OptionButton label="Cancelled" value={4} />
      </View>

      <View style={styles.footer}>
        <Button
          title="Cancel"
          color="gray"
          onPress={onCancel}
          disabled={saving}
        />
        <Button
          title={saving ? "Saving..." : "Save Changes"}
          onPress={handleSave}
          disabled={saving}
        />
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    padding: 20,
    paddingTop: 50,
    backgroundColor: "#fff",
  },
  heading: {
    fontSize: 24,
    fontWeight: "bold",
    marginBottom: 20,
  },
  input: {
    borderWidth: 1,
    borderColor: "#ccc",
    borderRadius: 6,
    padding: 10,
    marginTop: 5,
    marginBottom: 15,
  },
  multiline: {
    minHeight: 80,
    textAlignVertical: "top",
  },
  options: {
    flexDirection: "row",
    flexWrap: "wrap",
    marginTop: 8,
    marginBottom: 15,
  },
  footer: {
    flexDirection: "row",
    justifyContent: "space-around",
    marginVertical: 25,
  },
});