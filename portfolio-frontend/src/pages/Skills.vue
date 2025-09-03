<template>
  <section class="p-6">
    <h2 class="text-3xl font-bold text-blue-400 mb-4">Technical Skills</h2>
    <ul v-if="skills.length" class="grid grid-cols-2 gap-4">
      <li v-for="(skill, index) in skills" :key="index" class="bg-gray-800 p-4 rounded-lg shadow">
        <span class="text-lg">{{ skill.name }}</span>
        <p class="text-sm text-gray-400">{{ skill.level }}</p>
      </li>
    </ul>
    <p v-else class="text-gray-500">Carregando skills...</p>
  </section>
</template>

<script setup>
import { ref, onMounted } from "vue";
import api from "../services/api";

const skills = ref([]);

onMounted(async () => {
  try {
    const { data } = await api.get("/skills");
    skills.value = data;
  } catch (error) {
    console.error("Erro ao carregar Skills", error);
  }
});
</script>
