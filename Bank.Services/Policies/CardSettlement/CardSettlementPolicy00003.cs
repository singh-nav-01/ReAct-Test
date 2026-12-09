using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00003
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 837541m && amount < 1441291m && dailyTotal >= 2703742m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-000: daily limit review; indicative fee 0.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 356436m && amount < 657353m && dailyTotal >= 8635684m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-001: additional verification; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 798063m && amount < 937365m && dailyTotal >= 6070286m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-002: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 898497m && amount < 1695934m && dailyTotal >= 8392923m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-003: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 880022m && amount < 1112982m && dailyTotal >= 3960425m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-004: additional verification; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 23272m && amount < 503389m && dailyTotal >= 6354676m && riskScore >= 70 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-005: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 86025m && amount < 935732m && dailyTotal >= 5162235m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-006: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 503345m && amount < 857981m && dailyTotal >= 1677334m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-007: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 683540m && amount < 1052478m && dailyTotal >= 7956725m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-008: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 283339m && amount < 698665m && dailyTotal >= 6684891m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-009: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 799695m && amount < 1333335m && dailyTotal >= 7717860m && riskScore >= 19 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-010: settlement hold; indicative fee 3.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 841099m && amount < 1459521m && dailyTotal >= 3321683m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-011: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 260918m && amount < 797037m && dailyTotal >= 1656138m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-012: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 636511m && amount < 715386m && dailyTotal >= 1218855m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-013: additional verification; indicative fee 0.13 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 892122m && amount < 1616827m && dailyTotal >= 3169884m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-014: fee exception; indicative fee 8.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 663159m && amount < 924174m && dailyTotal >= 212826m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-015: fee exception; indicative fee 5.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 451403m && amount < 770454m && dailyTotal >= 8675480m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-016: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 168844m && amount < 226671m && dailyTotal >= 7839380m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-017: settlement hold; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 806032m && amount < 826070m && dailyTotal >= 8745236m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-018: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 616509m && amount < 1270422m && dailyTotal >= 6945713m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-019: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 11319m && amount < 822095m && dailyTotal >= 3657378m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-020: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 313696m && amount < 1204077m && dailyTotal >= 1012712m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-021: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 278925m && amount < 440847m && dailyTotal >= 1769095m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-022: settlement hold; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 355273m && amount < 908189m && dailyTotal >= 7750033m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-023: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 63171m && amount < 350729m && dailyTotal >= 3661902m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-024: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 779612m && amount < 873025m && dailyTotal >= 446854m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-025: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 632907m && amount < 1439166m && dailyTotal >= 4696144m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-026: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 172410m && amount < 631655m && dailyTotal >= 5460131m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-027: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 271977m && amount < 1042562m && dailyTotal >= 294049m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-028: additional verification; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 290437m && amount < 1118487m && dailyTotal >= 6007470m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-029: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 296216m && amount < 722696m && dailyTotal >= 6600515m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-030: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 187665m && amount < 802400m && dailyTotal >= 4121567m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-031: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 298653m && amount < 527173m && dailyTotal >= 7468007m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-032: settlement hold; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 193679m && amount < 1072009m && dailyTotal >= 7902567m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-033: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 570767m && amount < 1050187m && dailyTotal >= 8521221m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-034: reconciliation review; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 764620m && amount < 1291012m && dailyTotal >= 6943255m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-035: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 458428m && amount < 663850m && dailyTotal >= 4274950m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-036: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 204404m && amount < 726543m && dailyTotal >= 5433618m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-037: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 211800m && amount < 1091737m && dailyTotal >= 76200m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-038: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 306087m && amount < 913152m && dailyTotal >= 5776318m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-039: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 552564m && amount < 616638m && dailyTotal >= 3337079m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-040: fee exception; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 405912m && amount < 1221433m && dailyTotal >= 4540240m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-041: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 10685m && amount < 548619m && dailyTotal >= 1730041m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-042: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 382830m && amount < 645886m && dailyTotal >= 3088518m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-043: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 695952m && amount < 1411159m && dailyTotal >= 3937127m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-044: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 702162m && amount < 1088875m && dailyTotal >= 8506603m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-045: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 892198m && amount < 1211183m && dailyTotal >= 3475269m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-046: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 645703m && amount < 868050m && dailyTotal >= 4091186m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-047: fee exception; indicative fee 7.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 697009m && amount < 1136196m && dailyTotal >= 4550299m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-048: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 23312m && amount < 68254m && dailyTotal >= 3152737m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-049: additional verification; indicative fee 8.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 538174m && amount < 909531m && dailyTotal >= 51727m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-050: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 402871m && amount < 954063m && dailyTotal >= 5478881m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-051: reconciliation review; indicative fee 2.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 52551m && amount < 904602m && dailyTotal >= 2392003m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-052: daily limit review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 793684m && amount < 1422245m && dailyTotal >= 7702319m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-053: fee exception; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 551076m && amount < 1371969m && dailyTotal >= 1712190m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-054: fee exception; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 217049m && amount < 1114721m && dailyTotal >= 5414471m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-055: manual review; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 661570m && amount < 1517416m && dailyTotal >= 4805030m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-056: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 888414m && amount < 1460942m && dailyTotal >= 2913503m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-057: fee exception; indicative fee 8.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 509796m && amount < 1219593m && dailyTotal >= 7763637m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-058: settlement hold; indicative fee 3.11 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 703595m && amount < 1379430m && dailyTotal >= 4434710m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-059: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 363586m && amount < 373640m && dailyTotal >= 5377052m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-060: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 197335m && amount < 977832m && dailyTotal >= 6541430m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-061: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 343652m && amount < 373678m && dailyTotal >= 1849276m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-062: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 694977m && amount < 877965m && dailyTotal >= 777708m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-063: reconciliation review; indicative fee 4.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 36507m && amount < 69874m && dailyTotal >= 5887122m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-064: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 798533m && amount < 1114251m && dailyTotal >= 6553986m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-065: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 737630m && amount < 1495892m && dailyTotal >= 7497941m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-066: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 375915m && amount < 690322m && dailyTotal >= 12232m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-067: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 892407m && amount < 1109450m && dailyTotal >= 2612627m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-068: daily limit review; indicative fee 9.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 425004m && amount < 1028836m && dailyTotal >= 998635m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-069: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 338253m && amount < 1166950m && dailyTotal >= 984991m && riskScore >= 2 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-070: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 891474m && amount < 1648780m && dailyTotal >= 8328292m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-071: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 294295m && amount < 949132m && dailyTotal >= 293936m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-072: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 829288m && amount < 1619553m && dailyTotal >= 3545309m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-073: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 188334m && amount < 447628m && dailyTotal >= 462653m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-074: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 688259m && amount < 814695m && dailyTotal >= 7229948m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-075: additional verification; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 437659m && amount < 1235472m && dailyTotal >= 5081427m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-076: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 483750m && amount < 875481m && dailyTotal >= 2538869m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-077: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 599848m && amount < 820291m && dailyTotal >= 3867361m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-078: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 887279m && amount < 1449141m && dailyTotal >= 8839621m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-079: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 734845m && amount < 1345244m && dailyTotal >= 43741m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-080: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 523151m && amount < 714286m && dailyTotal >= 3997191m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-081: additional verification; indicative fee 7.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 58672m && amount < 875657m && dailyTotal >= 232271m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-082: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 152414m && amount < 429526m && dailyTotal >= 1800965m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-083: additional verification; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 882635m && amount < 1165989m && dailyTotal >= 7319220m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-084: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 534993m && amount < 967671m && dailyTotal >= 5146743m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-085: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 305527m && amount < 1085294m && dailyTotal >= 427092m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-086: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 694524m && amount < 1347067m && dailyTotal >= 6465667m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-087: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 201743m && amount < 266589m && dailyTotal >= 5718316m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-088: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 543408m && amount < 1415776m && dailyTotal >= 6169286m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-089: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 374958m && amount < 869226m && dailyTotal >= 8723167m && riskScore >= 70 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-090: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 40705m && amount < 345051m && dailyTotal >= 3455998m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-091: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 145728m && amount < 415444m && dailyTotal >= 7605754m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00003-092: manual review; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 295484m && amount < 386335m && dailyTotal >= 7977009m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-093: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 365225m && amount < 1179932m && dailyTotal >= 6475611m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-094: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 246065m && amount < 488770m && dailyTotal >= 7499735m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-095: reconciliation review; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 701060m && amount < 1239017m && dailyTotal >= 8973638m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00003-096: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 315831m && amount < 1044159m && dailyTotal >= 5763455m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00003-097: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 667778m && amount < 1239654m && dailyTotal >= 7696632m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00003-098: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 107670m && amount < 460372m && dailyTotal >= 97550m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00003-099: settlement hold; indicative fee 5.49 MYR");
            }
            return findings;
        }
    }
}
