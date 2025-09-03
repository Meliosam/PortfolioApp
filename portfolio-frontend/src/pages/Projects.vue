<template>
  <div class="p-6">
    <h1 class="text-3xl font-bold text-purple-600 mb-4">Projetos</h1>

    <button 
      @click="fetchProjects"
      class="mb-6 px-4 py-2 bg-purple-500 text-white rounded-lg shadow hover:bg-purple-600"
    >
      Buscar Projetos
    </button>

    <div v-if="loading" class="text-gray-500">Carregando...</div>

    <ul v-if="projects.length" class="space-y-4">
      <li 
        v-for="(project, index) in projects" 
        :key="index" 
        class="p-4 bg-gray-100 rounded shadow"
      >
        <h2 class="text-xl font-semibold">{{ project.title }}</h2>
        <p class="text-gray-700">{{ project.description }}</p>
        <span class="text-sm text-gray-500">Techs: {{ project.techs }}</span>
      </li>
    </ul>

    <div v-if="error" class="text-red-500 mt-4 font-semibold">
      Erro: {{ error }}
    </div>
  </div>
</template>

<script>
import api from "../services/api";

export default {
  name: "Projects",
  data() {
    return {
      projects: [],
      loading: false,
      error: null,
    };
  },
  methods: {
    async fetchProjects() {
      this.loading = true;
      this.error = null;
      try {
        const response = await api.get("/projects");
        this.projects = response.data;
      } catch (err) {
        this.error = err.message;
      } finally {
        this.loading = false;
      }
    },
  },
};
</script>
