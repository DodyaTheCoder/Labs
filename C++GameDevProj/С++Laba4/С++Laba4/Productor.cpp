#include "Productor.h"

Productor::~Productor() = default;

void Productor::IncreaseAmount(int num) {
	amount += num;
}