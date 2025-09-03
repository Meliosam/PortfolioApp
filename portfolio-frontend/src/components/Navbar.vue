<template>
  <nav class="bg-white shadow-md fixed w-full top-0 left-0 z-50">
    <div class="container mx-auto flex justify-between items-center p-4">
      <h1 class="text-xl font-bold text-blue-600">Meu Portfólio</h1>
      <ul class="flex space-x-6">
        <li>
          <RouterLink to="/sobre" class="hover:text-blue-500">Sobre</RouterLink>
        </li>
        <li>
          <RouterLink to="/skills" class="hover:text-blue-500">Skills</RouterLink>
        </li>
        <li>
          <RouterLink to="/projects" class="hover:text-blue-500">Projetos</RouterLink>
        </li>
        <li>
          <RouterLink to="/contact" class="hover:text-blue-500">Contato</RouterLink>
        </li>
      </ul>
    </div>
  </nav>
</template>

<script>
export default {
  name: "Navbar",
};
</script>
