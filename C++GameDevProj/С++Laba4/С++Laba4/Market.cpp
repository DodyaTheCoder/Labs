#include "Market.h"

bool Market::SellRes(Resource& res, int count, float*gold) {
	if (res.GetCount() < count) return false;

	if (!discs.contains(typeid(res))) {
		discs[typeid(res)] = 1.0f;
	}
	if (!selled.contains(typeid(res))) {
		selled[typeid(res)] = 0;
	}

	*gold += discs[typeid(res)] * res.GetCost() * count;
	selled[typeid(res)] += count;
	res.Change(-count);

	return true;
}

void Market::CountDiscounts() {
	discs.clear();
	for (auto r : selled) {
		discs[r.first] = std::pow(1.0f/r.second, 1.0/4.0);
	}
}

std::unordered_map<std::type_index, float> Market::GetDiscs() {
	return discs;
}