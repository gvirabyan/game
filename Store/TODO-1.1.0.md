# Bastion Road 1.1.0: что осталось сделать вручную

Уже сделано:
- механика «Связки» (Links), версия 1.1.0, тесты проходят;
- новые скриншоты (`Store/screenshots/`);
- тексты для Apple (`Store/RESUBMIT-4.3.md`);
- ветка `main` запушена;
- iOS-экспорт 1.1.0 закоммичен в `ios-export`, тег `v1.1.0` запушен, Codemagic запущен.

Ниже то, что можно сделать только руками.

---

## 1. Дождаться сборки в Codemagic (20–40 мин)
- https://codemagic.io/apps → Bastion Road → сборка по тегу `v1.1.0`.
- Если она **зелёная**, сборка ушла в TestFlight. Через 10–30 минут она появится в App Store Connect → TestFlight
  со статусом «Processing», потом «Ready to Submit».
- Если **красная**, пришлите мне лог Codemagic.
- Export Compliance, если спросят: «None of the algorithms mentioned above».

## 2. Записать видео геймплея (30–60 сек)
Запишите экран телефона (Android подойдёт, игра та же):
1. Карта → миссия 1 → Play. Появляется карточка **«NEW LINK! Crossfire»** → Got it.
2. Тап на пустую площадку → **Machine gun**.
3. Тап на соседнюю площадку: на карточке **Cannon** жёлтый бейдж «Crossfire» → построить.
   Появятся кабель и баннер **«LINK: Crossfire +25% fire rate»**.
4. Тап на башню: в панели виден «Crossfire».
5. Запустить волну, 10–15 секунд боя.
6. Если получится, покажите миссию 8+ или Endless, где связок несколько.

Сохраните как `.mp4`, до ~50 МБ.

## 3. App Store Connect: новая версия
App Store Connect → Bastion Road → **«+ Version or Platform» → iOS → 1.1.0**.

| Поле | Что вставить |
|---|---|
| Build | выбрать сборку 1.1.0 из TestFlight |
| Promotional Text | `RESUBMIT-4.3.md` §2 |
| Description | `RESUBMIT-4.3.md` §2 (целиком) |
| Keywords | `RESUBMIT-4.3.md` §2 |
| What's New | `New: Links. Build two different towers side by side and they team up into one of 15 combos.` |
| Screenshots 6.9"/6.7" | удалить старые → загрузить `Store/screenshots/iphone-6.7/01–06.png` |
| Screenshots 6.3"/6.1" | удалить старые → загрузить `Store/screenshots/iphone-6.1/01–06.png` |
| App Review → Notes | `RESUBMIT-4.3.md` §3 |
| App Review → Attachment | видео из шага 2 |

**App Information** (общая страница приложения):
- **Subtitle:** `Link towers. Stop the convoy.`
- **Age Rating** → ответить на новые вопросы: передача геопозиции — No, знакомства/социальные функции — No,
  UGC — No, всё остальное как раньше (`SUBMISSION.md` §9).

Потом **Add for Review → Submit**.

## 4. Апелляция (сразу после Submit)
- https://developer.apple.com/contact/app-store/?topic=appeal
- Приложение: Bastion Road, Apple ID 6832220428. Причина: Guideline 4.3(a).
- Текст из `RESUBMIT-4.3.md` §4. Подаётся **одна** апелляция.
- Перед отправкой проверьте фразу «I designed and built it from scratch»: код писался с ИИ-ассистентом.
  Если хотите строже, замените на «I designed it and developed it myself in Unity, with AI-assisted coding tools».

## 5. Google Play (по желанию, тот же релиз)
- Собрать AAB с versionCode **5** или выше (команда в `CLAUDE.md`, `BUILD_NUMBER=5`). Это могу сделать я.
- Play Console → новый релиз, обновить описание (RU-текст в `SUBMISSION.md` §10), загрузить
  `Store/screenshots/play-16x9/01–06.png`.

## 6. Ждать ответа (обычно 1–7 дней)
- **Одобрили:** выпускайте.
- **Снова 4.3:** пришлите мне ответ Apple дословно. Варианты: дополнить апелляцию или добавить вторую механику
  (развилки дороги и блокпосты).
- **Другая причина** (метаданные, реклама, ATT): пришлите текст, это обычно быстро исправляется.
