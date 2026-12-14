import http from 'k6/http';
import { check, sleep } from 'k6';
import { Counter } from 'k6/metrics';

const failedResponses = new Counter('failed_http_responses');

export const options = {
    stages: [
        { duration: '15s', target: 5 },
        { duration: '15s', target: 10 },
        { duration: '20s', target: 50 },
        { duration: '20s', target: 100 },
        { duration: '20s', target: 500 },
        { duration: '15s', target: 0 },
    ],

    thresholds: {
        http_req_failed: ['rate<0.01'],
        http_req_duration: ['p(95)<2000'],
        checks: ['rate>0.99'],
    },
};

const BASE_URL = 'https://bp-calculator-gk-audec9eahreghqet.germanywestcentral-01.azurewebsites.net';

export default function () {
    const response = http.get(BASE_URL);

    if (response.status !== 200) {
        failedResponses.add(1, {
            status: String(response.status),
        });
    }

    check(response, {
        'Homepage returns HTTP 200': (r) => r.status === 200,
    });

    sleep(1);
}