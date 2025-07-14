import sys
import json

def main():
    try:
        input_data = sys.stdin.read()
        data = json.loads(input_data)
    except Exception as e:
        print(f"Error parsing JSON: {e}", file=sys.stderr)
        return

    results = []
    for event in data:
        user_id = event.get('userId')
        is_fraud = False

        if event.get('action') == 'transfer' and event.get('amount', 0) > 10000:
            is_fraud = True

        if event.get('location') not in event.get('knownLocations', []):
            is_fraud = True

        results.append({
            'userId': user_id,
            'isFraud': is_fraud
        })

    print(json.dumps(results))

if __name__ == "__main__":
    main()
