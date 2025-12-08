#include <stdio.h>

int Calcute(int a,char operator, int b);

void main(){

    int a, b;
    char oper;
    scanf("%d %c %d", &a, &oper, &b);
    int res = Calcute(a,oper,b);
    printf("%d", res);
}


int Calcute(int a, char operator , int b){
    int res;
    switch(operator){
        case '+':             
        res = a + b;
        break;
    case '-':
        res = a - b;
        break;
    case '*':
        res = a * b;
        break;
    case '/':
        if (b != 0) {
            res = a / b;
        } else {
            printf("Ошибка: деление на ноль!\n");
            return 0;  // или exit(1);
        }
        break;
    default:
        printf("Неизвестный оператор: %c\n", operator);
        return 0;
    }
    return res;
}

