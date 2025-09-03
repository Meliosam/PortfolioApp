<template>
  <section class="p-6">
    <h2 class="text-3xl font-bold text-blue-400 mb-4">Certifications</h2>
    <ul v-if="certifications.length" class="space-y-4">
      <li v-for="(cert, index) in certifications" :key="index" class="bg-gray-800 p-4 rounded-lg shadow">
        <h3 class="text-lg font-semibold text-white">{{ cert.name }}</h3>
        <p class="text-gray-400">{{ cert.issuer }} - {{ cert.year }}</p>
      </li>
    </ul>
    <p v-else class="text-gray-500">Carregando certificações...</p>
  </section>
</template>

<script setup>
import { ref, onMounted } from "vue";
import api from "../services/api";

const certifications = ref([]);

onMounted(async () => {
  try {
    const { data } = await api.get("/certifications");
    certifications.value = data;
  } catch (error) {
    console.error("Erro ao carregar Certifications", error);
  }
});
</script>
