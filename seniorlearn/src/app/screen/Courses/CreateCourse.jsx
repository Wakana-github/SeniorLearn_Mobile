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

import {
  createCourse,
  updateCourse,
} from "../api/courseApi";

function getId(item) {
  return item.id || item._id?.$oid || item._id;
}

export default function CourseFormScreen({
  course,
  onCancel,
  onSaved,
}) {
  const [title, setTitle] = useState(course?.title || "");
  const [description, setDescription] = useState(
    course?.description || ""
  );
  const [mode, setMode] = useState(course?.mode ?? 0);
  const [courseType, setCourseType] = useState(
    course?.courseType ?? 0
  );
  const [frequency, setFrequency] = useState(
    course?.frequency ?? 1
  );
  const [isRecurring, setIsRecurring] = useState(
    course?.isRecurring ?? false
  );

  const [startDate, setStartDate] = useState(
    course?.startDate || "2027-02-01"
  );
  const [endDate, setEndDate] = useState(
    course?.endDate || "2027-02-01"
  );
  const [startTime, setStartTime] = useState(
    course?.startTime || "10:00:00"
  );
  const [duration, setDuration] = useState(
    String(course?.durationInMinutes ?? 60)
  );
  const [capacity, setCapacity] = useState(
    String(course?.capacity ?? 10)
  );

  const [saving, setSaving] = useState(false);

  async function handleSave() {
    if (!title.trim() || !description.trim()) {
      Alert.alert("Validation", "Please enter a title and description.");
      return;
    }

    if (
      !Number.isFinite(Number(duration)) ||
      Number(duration) <= 0 ||
      !Number.isFinite(Number(capacity)) ||
      Number(capacity) <= 0
    ) {
      Alert.alert(
        "Validation",
        "Duration and capacity must be positive numbers."
      );
      return;
    }

    if (
      !/^\d{4}-\d{2}-\d{2}$/.test(startDate) ||
      !/^\d{4}-\d{2}-\d{2}$/.test(endDate) ||
      endDate < startDate
    ) {
      Alert.alert(
        "Validation",
        "Please enter valid dates. End date must not be before start date."
      );
      return;
    }

    const courseData = {
      title: title.trim(),
      description: description.trim(),
      mode: Number(mode),
      courseType: Number(courseType),
      frequency: Number(frequency),
      isRecurring:
        Number(courseType) === 1 ? false : isRecurring,
      startDate,
      endDate,
      startTime,
      durationInMinutes: Number(duration),
      capacity: Number(capacity),
      prerequisites: course?.prerequisites || [],
      materials: course?.materials || [],
    };

    try {
      setSaving(true);

      if (course) {
        await updateCourse(getId(course), courseData);
      } else {
        await createCourse(courseData);
      }

      Alert.alert("Success", "Course saved successfully.");
      onSaved();
    } catch (err) {
      Alert.alert("Could not save course", err.message);
    } finally {
      setSaving(false);
    }
  }

  function OptionButton({ label, selected, onPress }) {
    return (
      <View style={{ marginRight: 8, marginBottom: 8 }}>
        <Button
          title={`${selected ? "✓ " : ""}${label}`}
          onPress={onPress}
          color={selected ? "#1769aa" : "#777"}
        />
      </View>
    );
  }

  return (
    <ScrollView style={styles.container}>
      <Text style={styles.heading}>
        {course ? "Edit Course" : "Create Course"}
      </Text>

      <Text>Title</Text>
      <TextInput
        style={styles.input}
        value={title}
        onChangeText={setTitle}
        placeholder="Course title"
      />

      <Text>Description</Text>
      <TextInput
        style={[styles.input, styles.multiline]}
        value={description}
        onChangeText={setDescription}
        multiline
        placeholder="Course description"
      />

      <Text>Mode</Text>
      <View style={styles.options}>
        <OptionButton
          label="Online"
          selected={mode === 0}
          onPress={() => setMode(0)}
        />
        <OptionButton
          label="On Premises"
          selected={mode === 1}
          onPress={() => setMode(1)}
        />
      </View>

      <Text>Course Type</Text>
      <View style={styles.options}>
        <OptionButton
          label="Single"
          selected={courseType === 0}
          onPress={() => setCourseType(0)}
        />
        <OptionButton
          label="Series"
          selected={courseType === 1}
          onPress={() => {
            setCourseType(1);
            setIsRecurring(false);
          }}
        />
      </View>

      <Text>Frequency</Text>
      <View style={styles.options}>
        <OptionButton
          label="Daily"
          selected={frequency === 0}
          onPress={() => setFrequency(0)}
        />
        <OptionButton
          label="Weekly"
          selected={frequency === 1}
          onPress={() => setFrequency(1)}
        />
        <OptionButton
          label="Monthly"
          selected={frequency === 2}
          onPress={() => setFrequency(2)}
        />
      </View>

      {courseType === 0 && (
        <>
          <Text>Recurring</Text>
          <View style={styles.options}>
            <OptionButton
              label="No"
              selected={!isRecurring}
              onPress={() => setIsRecurring(false)}
            />
            <OptionButton
              label="Yes"
              selected={isRecurring}
              onPress={() => setIsRecurring(true)}
            />
          </View>
        </>
      )}

      <Text>Start Date (YYYY-MM-DD)</Text>
      <TextInput
        style={styles.input}
        value={startDate}
        onChangeText={setStartDate}
        placeholder="2027-02-01"
      />

      <Text>End Date (YYYY-MM-DD)</Text>
      <TextInput
        style={styles.input}
        value={endDate}
        onChangeText={setEndDate}
        placeholder="2027-02-22"
      />

      <Text>Start Time (HH:mm:ss)</Text>
      <TextInput
        style={styles.input}
        value={startTime}
        onChangeText={setStartTime}
        placeholder="10:00:00"
      />

      <Text>Duration (minutes)</Text>
      <TextInput
        style={styles.input}
        value={duration}
        onChangeText={setDuration}
        keyboardType="numeric"
      />

      <Text>Capacity</Text>
      <TextInput
        style={styles.input}
        value={capacity}
        onChangeText={setCapacity}
        keyboardType="numeric"
      />

      <View style={styles.footer}>
        <Button
          title="Cancel"
          color="gray"
          onPress={onCancel}
          disabled={saving}
        />
        <Button
          title={saving ? "Saving..." : "Save Course"}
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