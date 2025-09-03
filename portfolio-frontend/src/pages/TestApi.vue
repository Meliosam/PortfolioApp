<template>
  <div class="p-6">
    <h1 class="text-2xl font-bold text-blue-500">Teste de API</h1>
    <button 
      @click="fetchSkills"
      class="mt-4 px-4 py-2 bg-green-500 text-white rounded-lg shadow hover:bg-green-600"
    >
      Buscar Skills
    </button>

    <div v-if="loading" class="mt-4 text-gray-500">Carregando...</div>

    <ul v-if="skills.length" class="mt-4 space-y-2">
      <li v-for="(skill, index) in skills" :key="index" class="p-2 bg-gray-100 rounded shadow">
        {{ skill.name }} - {{ skill.level }}
      </li>
    </ul>

    <div v-if="error" class="mt-4 text-red-500 font-semibold">
      Erro: {{ error }}
    </div>
  </div>
</template>

<script>
import api from "../services/api";

export default {
  name: "TestApi",
  data() {
    return {
      skills: [],
      loading: false,
      error: null,
    };
  },
  methods: {
    async fetchSkills() {
      this.loading = true;
      this.error = null;
      try {
        const response = await api.get("/skills");
        this.skills = response.data;
      } catch (err) {
        this.error = err.message;
      } finally {
        this.loading = false;
      }
    },
  },
};
</script>
