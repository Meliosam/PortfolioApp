<template>
  <section class="p-6 text-center">
    <h2 class="text-3xl font-bold text-blue-400 mb-4">Contact</h2>
    <div v-if="contact">
      <p class="text-gray-300">Email: <a :href="'mailto:' + contact.email" class="text-blue-400 hover:underline">{{ contact.email }}</a></p>
      <p class="text-gray-300">LinkedIn: <a :href="contact.linkedin" target="_blank" class="text-blue-400 hover:underline">Perfil</a></p>
      <p class="text-gray-300">GitHub: <a :href="contact.github" target="_blank" class="text-blue-400 hover:underline">Repositórios</a></p>
    </div>
    <p v-else class="text-gray-500">Carregando contatos...</p>
  </section>
</template>

<script setup>
import { ref, onMounted } from "vue";
import api from "../services/api";

const contact = ref(null);

onMounted(async () => {
  try {
    const { data } = await api.get("/contact");
    contact.value = data;
  } catch (error) {
    console.error("Erro ao carregar Contact", error);
  }
});
</script>
