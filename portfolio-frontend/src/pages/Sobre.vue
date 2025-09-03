<template>
  <section class="p-6 text-center">
    <h2 class="text-3xl font-bold text-blue-400 mb-4">Sobre mim</h2>
    <p v-if="sobre" class="text-gray-300 max-w-2xl mx-auto">{{ sobre.description }}</p>
    <p v-else class="text-gray-500">Carregando informações...</p>
  </section>
</template>

<script setup>
import { ref, onMounted } from "vue";
import api from "../services/api";

const sobre = ref(null); // Mudei para "sobre" para match com template

onMounted(async () => {
  try {
    const response = await api.get("/sobre");
    sobre.value = response.data;
  } catch (error) {
    console.error("Erro ao carregar sobre", error);
  }
});
</script>