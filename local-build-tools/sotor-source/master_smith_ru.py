STRINGS = {key: value.replace(r"\n", "\n") for key, value in
           (line.split("|", 1) for line in r"""
LOADED|[Мастер-кузнец] Мод загружен. В кузнице нажмите Ctrl+H, чтобы открыть меню заказов.
NO_ITEMS|[Мастер-кузнец] В снаряжении нет предметов, которые можно улучшить.
NOT_IN_TOWN|[Мастер-кузнец] Заказ можно сделать только в городе.
NO_SMITH|[Мастер-кузнец] В городе {TOWN_NAME} нет мастера-кузнеца.
NO_QUALITY|[Мастер-кузнец] Для этого предмета нет улучшений качества.
ORDER_PLACED|[Мастер-кузнец] Заказ принят. Осталось дней: {DAYS}.
DELIVERY_FAILED|[Мастер-кузнец] Не удалось повысить качество. Исходный предмет возвращён.
READY|В кузнице города {TOWN} готов заказ: {QUALITY} {ITEM}.
DELIVERED|В инвентарь доставлен предмет: {MODIFIER} {ITEM}.
SELECT_ITEM_TITLE|Выбор предмета для улучшения
SELECT_ITEM_DESC|Выберите предмет, который нужно улучшить.
NEXT|Далее
CANCEL|Отмена
SELECT_QUALITY_TITLE|Выбор качества
SELECT_QUALITY_DESC|Выберите нужное качество.
CALCULATE_PRICE|Рассчитать цену
BACK|Назад
CONFIRM_ORDER_TITLE|Подтверждение заказа
CONFIRM_ORDER_DESC|Предмет: {ITEM_NAME}\nКачество: {QUALITY}\n\n{STATS}
CONFIRM|Подтвердить
RUSH_STANDARD|Обычный заказ · дней: {RUSH_DAYS} · динаров: {RUSH_PRICE}
RUSH_ORDER|Срочный заказ · дней: {RUSH_DAYS} · динаров: {RUSH_PRICE}
PLACE_ORDER|Разместить заказ
NOT_ENOUGH_GOLD|Не хватает динаров. Нужно {PRICE}.
QUALITY_FINE|Отличное · дней: {DAYS}
QUALITY_MASTERWORK|Мастерское · дней: {DAYS}
QUALITY_LEGENDARY|Легендарное · дней: {DAYS}
ACTIVE_ORDERS_TITLE|Текущие заказы
ACTIVE_ORDERS_DESC|Выберите заказ, чтобы отменить его, или создайте новый.
ACTIVE_ORDER|{QUALITY} {ITEM} · осталось дней: {DAYS}
NEW_ORDER|Новый заказ
CLOSE|Закрыть
SELECT|Выбрать
CANCEL_ORDER_TITLE|Отмена заказа
CANCEL_ORDER_DESC|Отменить заказ?\n\n{QUALITY} {ITEM}\nОсталось дней: {DAYS}\nВозврат: {REFUND} динаров\n\nВы получите предмет обратно.
CANCEL_YES|Отменить с возвратом
ORDER_CANCELLED|[Мастер-кузнец] Заказ отменён. Предмет {ITEM} возвращён. Получено динаров: {REFUND}.
ORDER_PURGED|[Мастер-кузнец] Отменено недействительных заказов: {COUNT}. Возвращено динаров: {REFUND}.
ORDER_FAILED|[Мастер-кузнец] Не удалось оформить заказ. Попробуйте ещё раз.
ORDER_ITEM_MISSING|[Мастер-кузнец] Предмет для заказа недоступен. Заказ отменён. Возвращено динаров: {REFUND}.
START_MENU_TITLE|Мастер-кузнец
START_MENU_DESC|Что вы хотите заказать?
SINGLE_ORDER|Один предмет
BULK_ORDER|Несколько предметов
BULK_QUALITY_TITLE|Выбор качества для партии
BULK_QUALITY_DESC|Выберите качество для всех предметов в заказе.
BULK_SELECT_TITLE|Выбор предметов
BULK_SELECT_DESC|Выберите предметы для улучшения. Оплатить нужно весь заказ.
BULK_CONFIRM_TITLE|Подтверждение заказа партии
BULK_CONFIRM_DESC|Предметов: {COUNT}\nКачество: {QUALITY}\n\nСрок в днях: {DAYS}\nВсего динаров: {PRICE}
BULK_NO_ITEMS|[Мастер-кузнец] Ни один предмет нельзя улучшить до качества «{QUALITY}».
""".strip().splitlines())}
