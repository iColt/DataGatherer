
import os
import requests
from decimal import Decimal
from datetime import datetime
from zoneinfo import ZoneInfo


LOTTO_API_URL = (
    "https://developers.lotto.pl/api/open/v1/"
    "lotteries/info/game-jackpot"
)

LOTTO_GAME_TYPE = "EuroJackpot"


def get_jackpot():
    api_key = os.environ["LOTTO_API_KEY"]

    headers = {
        "Accept": "application/json",
        "secret": api_key
    }

    params = {
        "gameType": LOTTO_GAME_TYPE
    }

    response = requests.get(
        LOTTO_API_URL,
        headers=headers,
        params=params,
        timeout=30
    )

    if not response.ok:
        raise RuntimeError(
            f"LOTTO API error: HTTP {response.status_code}. "
            f"Response: {response.text[:1000]}"
        )

    data = response.json()

    if not isinstance(data, dict):
        raise ValueError("Unexpected LOTTO API response format")

    jackpot_value = data.get("jackpotValue")

    if jackpot_value is None:
        raise ValueError(
            f"jackpotValue missing in API response: {data}"
        )

    amount = Decimal(str(jackpot_value))

    if not amount.is_finite() or amount <= 0:
        raise ValueError(f"Invalid jackpot value: {amount}")

    return {
        "amount": amount,
        "closest_draw": data.get("closestDraw"),
        "jackpot_plus": data.get("jackpotPlusValue"),
        "raw_response": data
    }


def format_amount(amount):
    return f"{amount:,.0f}".replace(",", " ")


def send_telegram_message(message):
    bot_token = os.environ["TELEGRAM_BOT_TOKEN"]
    chat_id = os.environ["TELEGRAM_CHAT_ID"]

    url = (
        f"https://api.telegram.org/"
        f"bot{bot_token}/sendMessage"
    )

    response = requests.post(
        url,
        json={
            "chat_id": chat_id,
            "text": message
        },
        timeout=30
    )

    response.raise_for_status()

    result = response.json()

    if not result.get("ok"):
        raise RuntimeError(
            f"Telegram API error: {result}"
        )


def main():
    jackpot = get_jackpot()

    amount = jackpot["amount"]
    closest_draw = jackpot["closest_draw"]

    current_time = datetime.now(
        ZoneInfo("Europe/Warsaw")
    ).strftime("%d.%m.%Y %H:%M")

    message = (
        "🎰 EUROJACKPOT\n\n"
        f"💰 Jackpot: {format_amount(amount)} zł\n"
        f"📅 Next draw: {closest_draw or 'N/A'}\n\n"
        f"🕐 Updated: {current_time}\n"
        "🔗 https://www.lotto.pl/eurojackpot"
    )

    print(message)

    send_telegram_message(message)

    print("Telegram notification sent successfully.")


if __name__ == "__main__":
    main()
