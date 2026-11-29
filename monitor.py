import os
import requests

API_KEY = os.environ["LOTTO_API_KEY"]

URLS = [
    "https://developers.lotto.pl/api/open/v1/lotteries/info/game-jackpot",
    "https://developers.lotto.pl/api/api/open/v1/lotteries/info/game-jackpot"
]

for url in URLS:
    print(f"\nTesting: {url}")

    try:
        response = requests.get(
            url,
            headers={
                "Accept": "application/json",
                "secret": API_KEY
            },
            params={
                "gameType": "EuroJackpot"
            },
            timeout=30
        )

        print("Status:", response.status_code)
        print("Content-Type:", response.headers.get("Content-Type"))
        print("Server:", response.headers.get("Server"))
        print("Response:", response.text[:500])

    except requests.RequestException as ex:
        print("Request failed:", str(ex))
