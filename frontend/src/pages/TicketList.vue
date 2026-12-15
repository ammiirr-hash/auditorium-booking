<script setup>
import { ref, onMounted } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { getTickets } from '../api/tickets.js'

const items = ref([])
const screen = ref('loading')
const errorMessage = ref('')

async function loadTickets() {
  screen.value = 'loading'
  errorMessage.value = ''

  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (error) {
    errorMessage.value =
      'Не удалось загрузить список броней. Проверьте соединение с сервером.'
    screen.value = 'error'
    console.error(error)
  }
}

onMounted(loadTickets)
</script>

<template>
  <section>
    <h1>Брони аудиторий</h1>

    <p v-if="screen === 'loading'">
      Загрузка…
    </p>

    <p v-else-if="screen === 'empty'">
      Записей пока нет.
    </p>

    <div v-else-if="screen === 'data'">
      <TicketTable :items="items" />
    </div>

    <p v-else-if="screen === 'error'" class="error">
      {{ errorMessage }}
    </p>
  </section>
</template>

<style scoped>
.error {
  color: #e5484d;
}
</style>
