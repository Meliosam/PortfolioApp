<template>
  <section class="p-6">
    <h2 class="text-3xl font-bold text-blue-400 mb-4">Experience</h2>
    <ul v-if="experience.length" class="space-y-4">
      <li v-for="(job, index) in experience" :key="index" class="bg-gray-800 p-4 rounded-lg shadow">
        <h3 class="text-lg font-semibold text-white">{{ job.role }} @ {{ job.company }}</h3>
        <p class="text-gray-400">{{ job.period }}</p>
        <p class="text-gray-300">{{ job.description }}</p>
      </li>
    </ul>
    <p v-else class="text-gray-500">Carregando experiências...</p>
  </section>
</template>

<script setup>
import { ref, onMounted } from "vue";
import api from "../services/api";

const experience = ref([]);

onMounted(async () => {
  try {
    const { data } = await api.get("/experience");
    experience.value = data;
  } catch (error) {
    console.error("Erro ao carregar Experience", error);
  }
});
</script>
