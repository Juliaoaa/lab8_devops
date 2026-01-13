from flask import Flask, request, jsonify
import psycopg2
import datetime
import os
import logging

app = Flask(__name__)
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

def get_db_connection():
    return psycopg2.connect(
        host=os.getenv('DB_HOST', 'dbhost'),
        database=os.getenv('DB_NAME', 'Timofeeva'),
        user=os.getenv('DB_USER', 'postgres'),
        password=os.getenv('DB_PASSWORD', '15102005'),
        port=os.getenv('DB_PORT', '5432')
    )

@app.route('/', methods=['GET'])
def root():
    return jsonify({'status': 'ok'}), 200

@app.route('/api/process', methods=['POST'])
def process():
    try:
        data = request.get_json(silent=True)
        if not data:
            return jsonify({'error': 'Request body must be valid JSON'}), 400

        required_fields = [
            'original_name', 'processed_name',
            'original_price', 'processed_price',
            'original_quantity', 'processed_quantity',
            'category'
        ]
        for field in required_fields:
            if field not in data:
                return jsonify({'error': f'Missing required field: {field}'}), 400

        processed_at = datetime.datetime.utcnow()

        conn = get_db_connection()
        cursor = conn.cursor()

        cursor.execute("""
            INSERT INTO processed_products
            (original_name, processed_name, original_price, processed_price,
             original_quantity, processed_quantity, category, processed_at)
            VALUES (%s,%s,%s,%s,%s,%s,%s,%s)
            RETURNING id
        """, (
            data['original_name'],
            data['processed_name'],
            data['original_price'],
            data['processed_price'],
            data['original_quantity'],
            data['processed_quantity'],
            data['category'],
            processed_at
        ))

        record_id = cursor.fetchone()[0]
        conn.commit()
        cursor.close()
        conn.close()

        logger.info(f"Processed data saved with ID: {record_id}")

        return jsonify({
            'message': 'Saved successfully',
            'processed_id': record_id
        }), 200

    except Exception as e:
        logger.error(f"Error processing data: {str(e)}")
        return jsonify({'error': 'Internal server error', 'details': str(e)}), 500


@app.route('/api/health', methods=['GET'])
def health_check():
    return jsonify({'status': 'healthy', 'service': 'microservice2'}), 200

if __name__ == '__main__':
    try:
        conn = get_db_connection()
        conn.close()
        logger.info("Database connection successful")
    except Exception as e:
        logger.error(f"Database connection failed: {str(e)}")
    
    app.run(host='0.0.0.0', port=5001, debug=True)