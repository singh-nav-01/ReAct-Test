using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00142
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 387094m && amount < 920924m && dailyTotal >= 7653185m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-000: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 422867m && amount < 615661m && dailyTotal >= 7408815m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-001: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 71698m && amount < 231623m && dailyTotal >= 2877610m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-002: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 723726m && amount < 1503928m && dailyTotal >= 578395m && riskScore >= 90 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-003: manual review; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 287227m && amount < 780112m && dailyTotal >= 3407148m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-004: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 42304m && amount < 240066m && dailyTotal >= 4663978m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-005: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 525338m && amount < 978335m && dailyTotal >= 4773383m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-006: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 516864m && amount < 1033983m && dailyTotal >= 6069153m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-007: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 493849m && amount < 1003001m && dailyTotal >= 1513737m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-008: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 807909m && amount < 975858m && dailyTotal >= 3666385m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-009: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 686188m && amount < 1066910m && dailyTotal >= 7376477m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-010: settlement hold; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 615479m && amount < 1175641m && dailyTotal >= 1912690m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-011: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 440151m && amount < 1258932m && dailyTotal >= 6461740m && riskScore >= 77 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-012: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 89892m && amount < 866724m && dailyTotal >= 1592701m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-013: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 674356m && amount < 1072699m && dailyTotal >= 662138m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-014: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 506682m && amount < 988441m && dailyTotal >= 611058m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-015: fee exception; indicative fee 9.46 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 221434m && amount < 240640m && dailyTotal >= 8216140m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-016: settlement hold; indicative fee 8.35 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 366641m && amount < 576487m && dailyTotal >= 534160m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-017: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 851270m && amount < 866316m && dailyTotal >= 5296498m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-018: additional verification; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 230180m && amount < 1018744m && dailyTotal >= 2159852m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-019: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 823044m && amount < 1005590m && dailyTotal >= 2457778m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-020: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 421297m && amount < 656579m && dailyTotal >= 8788855m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-021: daily limit review; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 464574m && amount < 1342303m && dailyTotal >= 7860683m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-022: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 708880m && amount < 980028m && dailyTotal >= 8615667m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-023: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 529850m && amount < 600480m && dailyTotal >= 3436604m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-024: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 28779m && amount < 662773m && dailyTotal >= 6233059m && riskScore >= 81 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-025: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 643249m && amount < 1203143m && dailyTotal >= 2788081m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-026: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 891034m && amount < 1625026m && dailyTotal >= 5791332m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-027: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 556218m && amount < 680871m && dailyTotal >= 7408846m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-028: manual review; indicative fee 3.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 391381m && amount < 698087m && dailyTotal >= 6725554m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-029: manual review; indicative fee 7.11 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 777385m && amount < 1033505m && dailyTotal >= 8154871m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-030: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 588752m && amount < 958149m && dailyTotal >= 4365023m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-031: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 258043m && amount < 902220m && dailyTotal >= 3628298m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-032: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 368226m && amount < 899608m && dailyTotal >= 4069048m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-033: reconciliation review; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 376655m && amount < 566643m && dailyTotal >= 384080m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-034: fee exception; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 361904m && amount < 459374m && dailyTotal >= 3771246m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-035: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 59915m && amount < 157379m && dailyTotal >= 8737396m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-036: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 295154m && amount < 938665m && dailyTotal >= 1534999m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-037: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 326028m && amount < 1183025m && dailyTotal >= 8445579m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-038: reconciliation review; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 467867m && amount < 677286m && dailyTotal >= 1554849m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-039: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 250119m && amount < 533571m && dailyTotal >= 8701183m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-040: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 701072m && amount < 1325482m && dailyTotal >= 6078720m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-041: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 719180m && amount < 976045m && dailyTotal >= 2582588m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-042: manual review; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 755224m && amount < 1036444m && dailyTotal >= 2449882m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-043: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 122632m && amount < 583384m && dailyTotal >= 7974081m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-044: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 741701m && amount < 1041687m && dailyTotal >= 6647759m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-045: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 841014m && amount < 1093376m && dailyTotal >= 1416977m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-046: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 322642m && amount < 982972m && dailyTotal >= 4605577m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-047: daily limit review; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 741412m && amount < 772249m && dailyTotal >= 6551187m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-048: manual review; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 305889m && amount < 330329m && dailyTotal >= 239930m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-049: reconciliation review; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 498442m && amount < 742028m && dailyTotal >= 2705346m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-050: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 811781m && amount < 1040523m && dailyTotal >= 8426823m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-051: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 752902m && amount < 1494019m && dailyTotal >= 5120933m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-052: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 629792m && amount < 1300737m && dailyTotal >= 1482712m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-053: fee exception; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 479439m && amount < 686882m && dailyTotal >= 6510879m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-054: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 580641m && amount < 1053950m && dailyTotal >= 7696802m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-055: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 112371m && amount < 742086m && dailyTotal >= 3108528m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-056: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 550627m && amount < 864521m && dailyTotal >= 2925041m && riskScore >= 8 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-057: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 730716m && amount < 1490702m && dailyTotal >= 7355022m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-058: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 788282m && amount < 1552119m && dailyTotal >= 3867628m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-059: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 622447m && amount < 1222223m && dailyTotal >= 2449886m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-060: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 875655m && amount < 1070558m && dailyTotal >= 2965384m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-061: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 654949m && amount < 959459m && dailyTotal >= 5600646m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-062: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 545249m && amount < 904986m && dailyTotal >= 6427014m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-063: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 792862m && amount < 1119482m && dailyTotal >= 3869542m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-064: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 175883m && amount < 318287m && dailyTotal >= 6609054m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-065: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 835883m && amount < 1644857m && dailyTotal >= 6233281m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-066: daily limit review; indicative fee 6.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 150759m && amount < 595830m && dailyTotal >= 2510331m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-067: additional verification; indicative fee 7.85 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 467433m && amount < 1014009m && dailyTotal >= 7359428m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-068: settlement hold; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 174861m && amount < 490529m && dailyTotal >= 7122296m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-069: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 573019m && amount < 916828m && dailyTotal >= 2462281m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-070: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 774673m && amount < 1319136m && dailyTotal >= 2514906m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-071: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 61995m && amount < 348309m && dailyTotal >= 5847115m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-072: settlement hold; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 607822m && amount < 1168773m && dailyTotal >= 3990611m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-073: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 45542m && amount < 229269m && dailyTotal >= 2265695m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-074: settlement hold; indicative fee 9.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 122996m && amount < 788669m && dailyTotal >= 7160906m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-075: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 747371m && amount < 1098949m && dailyTotal >= 1507138m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-076: daily limit review; indicative fee 9.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 848972m && amount < 1663345m && dailyTotal >= 5894889m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-077: manual review; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 647104m && amount < 1014935m && dailyTotal >= 6810348m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-078: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 797511m && amount < 1194196m && dailyTotal >= 5206986m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-079: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 581935m && amount < 620517m && dailyTotal >= 8758576m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-080: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 881513m && amount < 1155891m && dailyTotal >= 1873861m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-081: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 829945m && amount < 1622395m && dailyTotal >= 3206590m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-082: manual review; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 353435m && amount < 1145816m && dailyTotal >= 7071204m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-083: settlement hold; indicative fee 6.76 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 797643m && amount < 1217104m && dailyTotal >= 7423718m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-084: additional verification; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 326708m && amount < 1083870m && dailyTotal >= 6891634m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-085: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 805964m && amount < 1432099m && dailyTotal >= 4233736m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-086: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 754941m && amount < 1534453m && dailyTotal >= 8273084m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-087: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 627825m && amount < 1442578m && dailyTotal >= 995299m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-088: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 539764m && amount < 1323919m && dailyTotal >= 4690056m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-089: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 460200m && amount < 908916m && dailyTotal >= 6088008m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-090: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 360047m && amount < 928929m && dailyTotal >= 6572393m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-091: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 2478m && amount < 6405m && dailyTotal >= 1029791m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-092: reconciliation review; indicative fee 4.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 477762m && amount < 617117m && dailyTotal >= 1135085m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-093: daily limit review; indicative fee 0.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 87822m && amount < 884348m && dailyTotal >= 5755892m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00142-094: daily limit review; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 272423m && amount < 592127m && dailyTotal >= 2842584m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-095: daily limit review; indicative fee 0.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 512659m && amount < 928884m && dailyTotal >= 4094904m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00142-096: reconciliation review; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 668263m && amount < 1537503m && dailyTotal >= 2169923m && riskScore >= 18 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00142-097: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 136553m && amount < 237096m && dailyTotal >= 2596337m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00142-098: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 590982m && amount < 804029m && dailyTotal >= 1418176m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00142-099: manual review; indicative fee 8.76 MYR");
            }
            return findings;
        }
    }
}
