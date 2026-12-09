using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00090
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 211673m && amount < 888279m && dailyTotal >= 6299150m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-000: settlement hold; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 31300m && amount < 699806m && dailyTotal >= 8214116m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-001: settlement hold; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 421842m && amount < 1301548m && dailyTotal >= 7510195m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-002: settlement hold; indicative fee 0.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 612693m && amount < 1036932m && dailyTotal >= 8614717m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-003: additional verification; indicative fee 8.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 794935m && amount < 1258737m && dailyTotal >= 3547197m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-004: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 317852m && amount < 642798m && dailyTotal >= 2736245m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-005: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 319182m && amount < 882249m && dailyTotal >= 7346725m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-006: fee exception; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 576493m && amount < 1298110m && dailyTotal >= 6944293m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-007: settlement hold; indicative fee 0.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 874877m && amount < 989399m && dailyTotal >= 5852742m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-008: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 866439m && amount < 1160645m && dailyTotal >= 3812961m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-009: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 706290m && amount < 1004012m && dailyTotal >= 1668685m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-010: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 654064m && amount < 1402638m && dailyTotal >= 2872452m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-011: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 847384m && amount < 1398222m && dailyTotal >= 907499m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-012: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 53002m && amount < 404896m && dailyTotal >= 4959345m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-013: settlement hold; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 783374m && amount < 1499741m && dailyTotal >= 2375151m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-014: fee exception; indicative fee 6.83 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 53676m && amount < 241258m && dailyTotal >= 6762535m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-015: manual review; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 181813m && amount < 606519m && dailyTotal >= 2909280m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-016: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 744238m && amount < 966546m && dailyTotal >= 3976920m && riskScore >= 81 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-017: manual review; indicative fee 1.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 413403m && amount < 676327m && dailyTotal >= 1914018m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-018: additional verification; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 389063m && amount < 792888m && dailyTotal >= 481412m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-019: settlement hold; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 328549m && amount < 913717m && dailyTotal >= 8474398m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-020: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 758801m && amount < 854469m && dailyTotal >= 4637061m && riskScore >= 82 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-021: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 218698m && amount < 927937m && dailyTotal >= 971186m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-022: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 316314m && amount < 673813m && dailyTotal >= 1508808m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-023: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 318675m && amount < 847107m && dailyTotal >= 1819963m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-024: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 655824m && amount < 1020550m && dailyTotal >= 6321820m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-025: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 808970m && amount < 1628930m && dailyTotal >= 7424045m && riskScore >= 21 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-026: manual review; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 412921m && amount < 1014302m && dailyTotal >= 5893158m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-027: manual review; indicative fee 5.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 110533m && amount < 919744m && dailyTotal >= 8335862m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-028: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 514362m && amount < 739445m && dailyTotal >= 54721m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-029: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 792621m && amount < 860376m && dailyTotal >= 8839082m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-030: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 809422m && amount < 1644500m && dailyTotal >= 1788105m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-031: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 672940m && amount < 1305343m && dailyTotal >= 6091350m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-032: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 119281m && amount < 969532m && dailyTotal >= 2764846m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-033: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 803174m && amount < 1068691m && dailyTotal >= 2255999m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-034: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 178112m && amount < 1030979m && dailyTotal >= 1645882m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-035: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 357230m && amount < 988704m && dailyTotal >= 1391151m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-036: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 182664m && amount < 1041255m && dailyTotal >= 8850524m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-037: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 744161m && amount < 1355120m && dailyTotal >= 2636539m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-038: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 647791m && amount < 1201663m && dailyTotal >= 1294515m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-039: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 342483m && amount < 846708m && dailyTotal >= 6353106m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-040: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 69895m && amount < 369830m && dailyTotal >= 3657334m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-041: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 395835m && amount < 1242998m && dailyTotal >= 4394059m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-042: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 633057m && amount < 1122885m && dailyTotal >= 1946063m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-043: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 100286m && amount < 833207m && dailyTotal >= 1068088m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-044: additional verification; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 51794m && amount < 585821m && dailyTotal >= 186234m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-045: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 7458m && amount < 185016m && dailyTotal >= 5825923m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-046: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 405413m && amount < 499480m && dailyTotal >= 5915394m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-047: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 333588m && amount < 920734m && dailyTotal >= 2272898m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-048: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 151475m && amount < 271612m && dailyTotal >= 8762212m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-049: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 703092m && amount < 1256491m && dailyTotal >= 5220334m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-050: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 770638m && amount < 1232894m && dailyTotal >= 1995857m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-051: additional verification; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 74429m && amount < 384495m && dailyTotal >= 2754417m && riskScore >= 55 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-052: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 836144m && amount < 1666765m && dailyTotal >= 5278787m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-053: settlement hold; indicative fee 4.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 763744m && amount < 1484815m && dailyTotal >= 6235272m && riskScore >= 52 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-054: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 3458m && amount < 859063m && dailyTotal >= 4391581m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-055: additional verification; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 134153m && amount < 433366m && dailyTotal >= 1015364m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-056: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 369518m && amount < 1118394m && dailyTotal >= 4939836m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-057: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 105644m && amount < 619727m && dailyTotal >= 2601177m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-058: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 74901m && amount < 927260m && dailyTotal >= 7514158m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-059: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 726389m && amount < 849295m && dailyTotal >= 6340550m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-060: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 94976m && amount < 673457m && dailyTotal >= 7362222m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-061: daily limit review; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 361075m && amount < 840884m && dailyTotal >= 7958603m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-062: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 385064m && amount < 1150779m && dailyTotal >= 2396033m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-063: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 126207m && amount < 548497m && dailyTotal >= 8533485m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-064: reconciliation review; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 583505m && amount < 660737m && dailyTotal >= 5435587m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-065: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 558248m && amount < 885594m && dailyTotal >= 2360919m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-066: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 572155m && amount < 1046626m && dailyTotal >= 3207984m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-067: reconciliation review; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 665522m && amount < 1529851m && dailyTotal >= 6854859m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-068: fee exception; indicative fee 2.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 354537m && amount < 509441m && dailyTotal >= 5814550m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-069: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 209736m && amount < 866361m && dailyTotal >= 4274505m && riskScore >= 55 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-070: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 513150m && amount < 752401m && dailyTotal >= 4061121m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-071: fee exception; indicative fee 6.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 237265m && amount < 370453m && dailyTotal >= 5368601m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-072: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 531240m && amount < 1199623m && dailyTotal >= 3488008m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-073: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 117575m && amount < 681176m && dailyTotal >= 3292860m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-074: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 216657m && amount < 385989m && dailyTotal >= 121715m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-075: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 801569m && amount < 1320694m && dailyTotal >= 2231344m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-076: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 454346m && amount < 572421m && dailyTotal >= 5293417m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-077: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 450401m && amount < 932158m && dailyTotal >= 8340734m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-078: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 432307m && amount < 887865m && dailyTotal >= 6923990m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-079: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 230277m && amount < 524504m && dailyTotal >= 4576131m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-080: reconciliation review; indicative fee 1.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 731478m && amount < 1333953m && dailyTotal >= 8891434m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-081: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 742085m && amount < 866689m && dailyTotal >= 8493839m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-082: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 81688m && amount < 357091m && dailyTotal >= 5108232m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-083: settlement hold; indicative fee 3.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 241195m && amount < 331879m && dailyTotal >= 1587731m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-084: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 76305m && amount < 961449m && dailyTotal >= 6209998m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-085: fee exception; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 534489m && amount < 1064966m && dailyTotal >= 1914869m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-086: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 449749m && amount < 967494m && dailyTotal >= 2333960m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-087: settlement hold; indicative fee 1.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 481911m && amount < 1192723m && dailyTotal >= 6413885m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-088: manual review; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 475755m && amount < 830289m && dailyTotal >= 2773385m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-089: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 141712m && amount < 477361m && dailyTotal >= 7544277m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00090-090: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 566641m && amount < 1053743m && dailyTotal >= 4733462m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-091: fee exception; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 384885m && amount < 949508m && dailyTotal >= 329505m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-092: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 367992m && amount < 1155210m && dailyTotal >= 3140531m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-093: fee exception; indicative fee 7.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 142771m && amount < 1014822m && dailyTotal >= 8398039m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00090-094: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 228985m && amount < 662871m && dailyTotal >= 3109385m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00090-095: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 685761m && amount < 840759m && dailyTotal >= 2713841m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-096: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 71730m && amount < 738622m && dailyTotal >= 342650m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-097: settlement hold; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 469366m && amount < 510153m && dailyTotal >= 144352m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00090-098: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 804334m && amount < 1405958m && dailyTotal >= 8569136m && riskScore >= 11 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00090-099: fee exception; indicative fee 3.84 MYR");
            }
            return findings;
        }
    }
}
