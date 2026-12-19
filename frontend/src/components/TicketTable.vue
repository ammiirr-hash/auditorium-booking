<script setup>
defineProps({
  items: { type: Array, required: true }
})

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Завершена',
  Cancelled: 'Отменена'
}

const statusClasses = {
  New: 'new',
  InProgress: 'progress',
  Closed: 'closed',
  Cancelled: 'cancelled'
}
</script>

<template>
  <div class="table-card">
    <div class="table-header">
      <div>
        <h2>Список броней</h2>
        <p>Все заявки на бронирование аудиторий</p>
      </div>
      <span class="count">{{ items.length }} заявок</span>
    </div>

    <div class="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Номер</th>
            <th>Тема</th>
            <th>Описание</th>
            <th>Аудитория</th>
            <th>Преподаватель</th>
            <th>Статус</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="item in items" :key="item.id">
            <td class="number">#{{ item.number }}</td>
            <td class="title">{{ item.title }}</td>
            <td class="description">{{ item.description }}</td>
            <td>
              <span class="auditorium">
                {{ item.siteName || 'Не указана' }}
              </span>
            </td>
            <td>
              {{ item.assigneeName || 'Не назначен' }}
            </td>
            <td>
              <span
                class="status"
                :class="statusClasses[item.status] || 'unknown'"
              >
                {{ statusLabels[item.status] || item.status }}
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
.table-card {
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 4px 18px rgba(0, 0, 0, 0.04);
}

.table-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
  padding: 22px 24px;
}

.table-header h2 {
  margin: 0;
  font-size: 1.2rem;
}

.table-header p {
  margin: 6px 0 0;
  color: #858b98;
  font-size: 0.9rem;
}

.count {
  padding: 7px 12px;
  border-radius: 20px;
  background: rgba(79, 124, 255, 0.12);
  color: #4f7cff;
  font-weight: 600;
  white-space: nowrap;
}

.table-wrap {
  overflow-x: auto;
}

table {
  width: 100%;
  min-width: 850px;
  border-collapse: collapse;
}

th,
td {
  padding: 15px 18px;
  text-align: left;
}

th {
  background: rgba(128, 128, 128, 0.07);
  color: #858b98;
  font-size: 0.78rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.04em;
}

td {
  font-size: 0.9rem;
}

tbody tr + tr td {
  border-top: 1px solid var(--border);
}

tbody tr:hover {
  background: rgba(79, 124, 255, 0.04);
}

.number {
  color: #4f7cff;
  font-weight: 700;
  white-space: nowrap;
}

.title {
  font-weight: 600;
  min-width: 150px;
}

.description {
  color: #858b98;
  max-width: 260px;
  line-height: 1.5;
}

.auditorium {
  font-weight: 600;
  white-space: nowrap;
}

.status {
  display: inline-block;
  padding: 6px 11px;
  border-radius: 20px;
  font-size: 0.82rem;
  font-weight: 600;
  white-space: nowrap;
}

.status.new {
  background: rgba(79, 124, 255, 0.13);
  color: #4f7cff;
}

.status.progress {
  background: rgba(240, 160, 30, 0.16);
  color: #c5830b;
}

.status.closed {
  background: rgba(40, 170, 90, 0.14);
  color: #1f9d55;
}

.status.cancelled {
  background: rgba(128, 128, 128, 0.16);
  color: #858b98;
}

.status.unknown {
  background: rgba(128, 128, 128, 0.16);
  color: inherit;
}

@media (max-width: 600px) {
  .table-header {
    padding: 16px;
  }
}
</style>