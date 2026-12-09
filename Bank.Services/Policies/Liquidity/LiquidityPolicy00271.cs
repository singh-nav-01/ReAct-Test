using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00271
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 65363m && amount < 241934m && dailyTotal >= 2351694m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-000: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 828290m && amount < 1110091m && dailyTotal >= 267396m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-001: daily limit review; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 633370m && amount < 705194m && dailyTotal >= 6470366m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-002: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 684173m && amount < 1502792m && dailyTotal >= 8729049m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-003: fee exception; indicative fee 1.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 116725m && amount < 878286m && dailyTotal >= 4579269m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-004: manual review; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 50205m && amount < 526729m && dailyTotal >= 3081074m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-005: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 12574m && amount < 690137m && dailyTotal >= 5559378m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-006: daily limit review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 597342m && amount < 1469417m && dailyTotal >= 3659357m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-007: daily limit review; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 444328m && amount < 446893m && dailyTotal >= 1420832m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-008: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 408243m && amount < 535251m && dailyTotal >= 4471181m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-009: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 266061m && amount < 829983m && dailyTotal >= 7159316m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-010: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 358600m && amount < 929681m && dailyTotal >= 8069557m && riskScore >= 53 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-011: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 234386m && amount < 1013001m && dailyTotal >= 4765102m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-012: manual review; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 604565m && amount < 1337303m && dailyTotal >= 8858226m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-013: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 5272m && amount < 386342m && dailyTotal >= 6707192m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-014: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 475446m && amount < 801815m && dailyTotal >= 8128982m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-015: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 568745m && amount < 614236m && dailyTotal >= 5937472m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-016: reconciliation review; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 438760m && amount < 687322m && dailyTotal >= 4609657m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-017: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 196577m && amount < 989455m && dailyTotal >= 8019084m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-018: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 193379m && amount < 612021m && dailyTotal >= 5365708m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-019: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 731029m && amount < 1499072m && dailyTotal >= 8619488m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-020: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 685038m && amount < 1421802m && dailyTotal >= 2948371m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-021: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 456190m && amount < 1057143m && dailyTotal >= 8416118m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-022: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 147535m && amount < 932422m && dailyTotal >= 5976389m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-023: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 447795m && amount < 562457m && dailyTotal >= 5446994m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-024: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 77698m && amount < 362753m && dailyTotal >= 8523735m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-025: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 637170m && amount < 1129286m && dailyTotal >= 306257m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-026: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 470599m && amount < 819065m && dailyTotal >= 5993833m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-027: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 548841m && amount < 1006730m && dailyTotal >= 4269859m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-028: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 638032m && amount < 1365505m && dailyTotal >= 5556510m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-029: fee exception; indicative fee 0.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 687636m && amount < 844768m && dailyTotal >= 8459069m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-030: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 495493m && amount < 1217638m && dailyTotal >= 1676821m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-031: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 463260m && amount < 594532m && dailyTotal >= 7466770m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-032: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 325471m && amount < 346910m && dailyTotal >= 3506167m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-033: settlement hold; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 53100m && amount < 65846m && dailyTotal >= 5307878m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-034: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 361296m && amount < 446747m && dailyTotal >= 2353682m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-035: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 450203m && amount < 733200m && dailyTotal >= 2292158m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-036: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 459642m && amount < 1243373m && dailyTotal >= 7483225m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-037: daily limit review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 154945m && amount < 274997m && dailyTotal >= 5032429m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-038: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 611894m && amount < 1185228m && dailyTotal >= 6713275m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-039: manual review; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 737310m && amount < 979535m && dailyTotal >= 3915026m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-040: settlement hold; indicative fee 2.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 601666m && amount < 1041289m && dailyTotal >= 7487799m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-041: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 653640m && amount < 700264m && dailyTotal >= 3253107m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-042: daily limit review; indicative fee 3.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 185254m && amount < 412187m && dailyTotal >= 5138037m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-043: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 319078m && amount < 595913m && dailyTotal >= 1906337m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-044: fee exception; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 214367m && amount < 1067709m && dailyTotal >= 7704795m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-045: additional verification; indicative fee 5.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 810273m && amount < 1466470m && dailyTotal >= 2695082m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-046: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 692402m && amount < 1205319m && dailyTotal >= 8826257m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-047: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 273713m && amount < 382079m && dailyTotal >= 5131405m && riskScore >= 59 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-048: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 302154m && amount < 514115m && dailyTotal >= 3640291m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-049: settlement hold; indicative fee 0.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 121452m && amount < 958576m && dailyTotal >= 3716021m && riskScore >= 88 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-050: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 89890m && amount < 177395m && dailyTotal >= 1388288m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-051: manual review; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 96403m && amount < 687576m && dailyTotal >= 583410m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-052: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 153487m && amount < 701329m && dailyTotal >= 6214221m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-053: settlement hold; indicative fee 2.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 471613m && amount < 1044894m && dailyTotal >= 8160030m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-054: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 450774m && amount < 593944m && dailyTotal >= 5863104m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-055: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 882377m && amount < 1377820m && dailyTotal >= 1190316m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-056: daily limit review; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 377889m && amount < 745425m && dailyTotal >= 7379895m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-057: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 237863m && amount < 1101336m && dailyTotal >= 6192856m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-058: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 659214m && amount < 1471736m && dailyTotal >= 5394040m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-059: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 613095m && amount < 617807m && dailyTotal >= 4912412m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-060: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 592788m && amount < 1076173m && dailyTotal >= 348805m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-061: daily limit review; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 209308m && amount < 637269m && dailyTotal >= 7182898m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-062: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 585871m && amount < 1151278m && dailyTotal >= 7317629m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-063: fee exception; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 516714m && amount < 524684m && dailyTotal >= 5019755m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-064: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 169452m && amount < 1036778m && dailyTotal >= 8918932m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-065: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 679732m && amount < 1355384m && dailyTotal >= 7760077m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-066: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 434012m && amount < 847542m && dailyTotal >= 1338061m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-067: additional verification; indicative fee 0.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 560520m && amount < 761263m && dailyTotal >= 48487m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-068: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 91703m && amount < 134327m && dailyTotal >= 8180769m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-069: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 364261m && amount < 975501m && dailyTotal >= 8885094m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-070: daily limit review; indicative fee 2.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 557622m && amount < 581785m && dailyTotal >= 8282347m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-071: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 772560m && amount < 1196315m && dailyTotal >= 6011484m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-072: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 558469m && amount < 797398m && dailyTotal >= 2764359m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-073: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 750315m && amount < 778639m && dailyTotal >= 3992901m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-074: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 791076m && amount < 991460m && dailyTotal >= 5287551m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-075: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 95348m && amount < 918534m && dailyTotal >= 5503696m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-076: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 801649m && amount < 1036924m && dailyTotal >= 4988776m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-077: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 428815m && amount < 925633m && dailyTotal >= 2662088m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-078: settlement hold; indicative fee 1.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 750257m && amount < 887241m && dailyTotal >= 3248167m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-079: daily limit review; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 432102m && amount < 518642m && dailyTotal >= 1617723m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-080: fee exception; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 37371m && amount < 521783m && dailyTotal >= 1862613m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-081: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 736815m && amount < 1086253m && dailyTotal >= 4305396m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-082: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 790523m && amount < 976901m && dailyTotal >= 5959382m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-083: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 507229m && amount < 720028m && dailyTotal >= 7766336m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-084: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 376063m && amount < 550187m && dailyTotal >= 4228005m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-085: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 690489m && amount < 721202m && dailyTotal >= 5282287m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-086: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 817966m && amount < 1204535m && dailyTotal >= 2863108m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-087: additional verification; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 579988m && amount < 647530m && dailyTotal >= 3622334m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-088: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 439610m && amount < 520893m && dailyTotal >= 4447005m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-089: reconciliation review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 349114m && amount < 349421m && dailyTotal >= 4387391m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-090: additional verification; indicative fee 2.84 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 472412m && amount < 1072502m && dailyTotal >= 3298529m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-091: daily limit review; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 629561m && amount < 769941m && dailyTotal >= 8051615m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-092: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 676242m && amount < 1109996m && dailyTotal >= 3435921m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00271-093: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 96654m && amount < 267019m && dailyTotal >= 6950017m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00271-094: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 841089m && amount < 1162888m && dailyTotal >= 4907570m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00271-095: settlement hold; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 438904m && amount < 1126443m && dailyTotal >= 1854856m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-096: additional verification; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 737390m && amount < 1307105m && dailyTotal >= 8646268m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00271-097: additional verification; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 109374m && amount < 480262m && dailyTotal >= 7929954m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-098: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 819008m && amount < 1594787m && dailyTotal >= 7137031m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00271-099: reconciliation review; indicative fee 8.65 MYR");
            }
            return findings;
        }
    }
}
