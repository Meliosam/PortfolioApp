import { createRouter, createWebHistory } from "vue-router";

import Sobre from "../pages/sobre.vue";          // certo
import Skills from "../pages/Skills.vue";
import Projects from "../pages/Projects.vue";
import Certifications from "../pages/Certifications.vue";
import Experience from "../pages/Experience.vue";
import Contact from "../pages/Contact.vue";
import TestApi from "../pages/TestApi.vue"; // 🔥 novo


const routes = [
  { path: "/sobre", component: Sobre },
  { path: "/skills", component: Skills },
  { path: "/projects", component: Projects },
  { path: "/certifications", component: Certifications },
  { path: "/experience", component: Experience },
  { path: "/contact", component: Contact },
  { path: "/test", component: TestApi }, // 🔥 rota para testar API
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;
