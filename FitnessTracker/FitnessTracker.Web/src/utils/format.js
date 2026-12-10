/**
 * Преобразует дату ГГГГ-ММ-ДД в формат ДД.ММ.ГГГГ без участия часовых поясов.
 */
export function formatDate(isoDate) {
  if (!isoDate) {
    return '';
  }

  const [year, month, day] = isoDate.split('-');

  return `${day}.${month}.${year}`;
}

/**
 * Возвращает сегодняшнюю дату в формате ГГГГ-ММ-ДД.
 */
export function todayIso() {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');

  return `${year}-${month}-${day}`;
}

/**
 * Возвращает текущий месяц в формате ГГГГ-ММ.
 */
export function currentMonthIso() {
  return todayIso().slice(0, 7);
}
