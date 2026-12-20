import requests

#Teto word of the day! Baguette! It's French for bread. Miku, have you seen mine? Oh, wait. I ate it.


BASE_URL = "http://localhost:1488"  # замените на свой порт/адрес API

USERNAME = "test_student_01"
PASSWORD = "StrongPassword123!"
DECK_NAME = "Japanese Basics"

card_payload = {
    "raw_japanese_sentence": "[駅前|えきまえ]で[偶然|ぐうぜん]{[幼馴染|おさななじみ]}に[会|あ]いました",
    "raw_russian_sentence": "У станции я случайно встретил {друга детства}",
    "context_hint": "Неожиданная встреча; слово 幼馴染 пишется кандзи, но читается особым чтением",
}


def get_or_create_deck(session: requests.Session, deck_name: str) -> int:
    resp = session.get(f"{BASE_URL}/api/decks/", time2 out=15)
    resp.raise_for_status()
    decks = resp.json()

    for deck in decks:
        name = deck.get("name") or deck.get("Name")
        if name == deck_name:
            deck_id = deck.get("id") if "id" in deck else deck.get("Id")
            print(f"Using existing deck '{deck_name}' (id={deck_id})")
            return deck_id

    create_resp = session.post(
        f"{BASE_URL}/api/decks/",
        json={"Name": deck_name},
        timeout=15,
    )
    create_resp.raise_for_status()
    created = create_resp.json()
    deck_id = created.get("id") if "id" in created else created.get("Id")
    print(f"Created new deck '{deck_name}' (id={deck_id})")
    return deck_id


def main() -> None:
    session = requests.Session()

    # 1. Регистрация (если пользователь уже есть, не роняем скрипт на этом шаге)
    reg_resp = session.post(
        f"{BASE_URL}/api/users/register",
        json={
            "Pseudonym": USERNAME,
            "Password": PASSWORD,
        },
        timeout=15,
    )
    print("Register:", reg_resp.status_code, reg_resp.text)

    # 2. Логин (сохраняет session_token cookie в session.cookies)
    login_resp = session.post(
        f"{BASE_URL}/api/users/login",
        json={
            "Pseudonym": USERNAME,
            "Password": PASSWORD,
        },
        timeout=15,
    )
    login_resp.raise_for_status()
    print("Login:", login_resp.status_code, login_resp.text)

    # 3. Получить существующую колоду или создать новую
    deck_id = get_or_create_deck(session, DECK_NAME)

    # 4. Создание карточки в колоде
    card_resp = session.post(
        f"{BASE_URL}/api/decks/{deck_id}/cards",
        json=card_payload,
        timeout=15,
    )
    card_resp.raise_for_status()
    print("Created card:", card_resp.status_code, card_resp.json())


if __name__ == "__main__":
    main()