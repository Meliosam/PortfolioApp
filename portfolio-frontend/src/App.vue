<template>
  <div class="flex flex-col min-h-screen">
    <Navbar />

    <main class="flex-1 container mx-auto pt-20 px-4">
      <RouterView />
    </main>

    <Footer />
  </div>
</template>

<script>
import Navbar from "./components/Navbar.vue";
import Footer from "./components/Footer.vue";

export default {
  name: "App",
  components: { Navbar, Footer },
};
</script>
