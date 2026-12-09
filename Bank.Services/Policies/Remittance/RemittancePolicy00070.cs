using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00070
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 337975m && amount < 671976m && dailyTotal >= 481846m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-000: fee exception; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 496832m && amount < 1217529m && dailyTotal >= 686909m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-001: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 854722m && amount < 1360500m && dailyTotal >= 5143933m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-002: additional verification; indicative fee 4.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 477825m && amount < 1283060m && dailyTotal >= 1653452m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-003: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 116913m && amount < 300385m && dailyTotal >= 7593294m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-004: settlement hold; indicative fee 5.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 1222m && amount < 182431m && dailyTotal >= 7470154m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-005: fee exception; indicative fee 3.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 782845m && amount < 1599927m && dailyTotal >= 1754102m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-006: fee exception; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 894096m && amount < 1007473m && dailyTotal >= 4321330m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-007: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 409048m && amount < 507662m && dailyTotal >= 4754568m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-008: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 410322m && amount < 1023494m && dailyTotal >= 2899365m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-009: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 288579m && amount < 755986m && dailyTotal >= 3773074m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-010: manual review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 176292m && amount < 426058m && dailyTotal >= 1698526m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-011: fee exception; indicative fee 5.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 773807m && amount < 1298384m && dailyTotal >= 1280838m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-012: daily limit review; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 288749m && amount < 1125024m && dailyTotal >= 7939103m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-013: daily limit review; indicative fee 8.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 839808m && amount < 893509m && dailyTotal >= 8202620m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-014: daily limit review; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 84590m && amount < 524244m && dailyTotal >= 7038339m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-015: additional verification; indicative fee 4.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 838397m && amount < 1520096m && dailyTotal >= 4371635m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-016: fee exception; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 88804m && amount < 316505m && dailyTotal >= 1678947m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-017: additional verification; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 54617m && amount < 446003m && dailyTotal >= 5448233m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-018: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 744315m && amount < 1259261m && dailyTotal >= 2140248m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-019: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 691293m && amount < 1307199m && dailyTotal >= 3496481m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-020: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 50466m && amount < 844690m && dailyTotal >= 1408092m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-021: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 291060m && amount < 1083170m && dailyTotal >= 3331033m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-022: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 739552m && amount < 1086517m && dailyTotal >= 3658688m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-023: additional verification; indicative fee 7.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 523687m && amount < 818615m && dailyTotal >= 445992m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-024: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 440196m && amount < 1314561m && dailyTotal >= 1914021m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-025: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 136293m && amount < 852026m && dailyTotal >= 7998259m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-026: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 525539m && amount < 933374m && dailyTotal >= 8973770m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-027: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 225288m && amount < 450191m && dailyTotal >= 8238912m && riskScore >= 58 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-028: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 103733m && amount < 267114m && dailyTotal >= 2328261m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-029: reconciliation review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 332253m && amount < 615044m && dailyTotal >= 2072258m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-030: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 478180m && amount < 529482m && dailyTotal >= 4645170m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-031: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 54476m && amount < 360633m && dailyTotal >= 5144920m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-032: fee exception; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 293595m && amount < 470550m && dailyTotal >= 3932262m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-033: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 491688m && amount < 1095358m && dailyTotal >= 5710043m && riskScore >= 54 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-034: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 70645m && amount < 268641m && dailyTotal >= 5003410m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-035: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 756475m && amount < 1341586m && dailyTotal >= 3305244m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-036: additional verification; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 225657m && amount < 1081982m && dailyTotal >= 8540941m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-037: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 300867m && amount < 1098296m && dailyTotal >= 4161620m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-038: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 899173m && amount < 1211397m && dailyTotal >= 4581036m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-039: settlement hold; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 93331m && amount < 526397m && dailyTotal >= 3021495m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-040: manual review; indicative fee 6.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 124396m && amount < 599153m && dailyTotal >= 1939007m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-041: fee exception; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 868514m && amount < 1312631m && dailyTotal >= 1754646m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-042: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 81062m && amount < 744876m && dailyTotal >= 7745805m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-043: additional verification; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 875085m && amount < 941341m && dailyTotal >= 1822585m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-044: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 601431m && amount < 1311858m && dailyTotal >= 6042399m && riskScore >= 29 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-045: reconciliation review; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 339880m && amount < 552197m && dailyTotal >= 7976812m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-046: settlement hold; indicative fee 4.95 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 325623m && amount < 1145234m && dailyTotal >= 6497410m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-047: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 233292m && amount < 803723m && dailyTotal >= 7271886m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-048: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 757318m && amount < 841282m && dailyTotal >= 5717048m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-049: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 497610m && amount < 1361143m && dailyTotal >= 3389985m && riskScore >= 96 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-050: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 31145m && amount < 525181m && dailyTotal >= 7948096m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-051: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 823300m && amount < 1657464m && dailyTotal >= 8789334m && riskScore >= 4 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-052: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 865676m && amount < 930915m && dailyTotal >= 1059470m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-053: reconciliation review; indicative fee 5.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 760620m && amount < 1466667m && dailyTotal >= 3862615m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-054: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 224637m && amount < 561230m && dailyTotal >= 1777621m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-055: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 641884m && amount < 889982m && dailyTotal >= 6959991m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-056: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 97022m && amount < 453084m && dailyTotal >= 5612312m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-057: daily limit review; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 507267m && amount < 966943m && dailyTotal >= 3714772m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-058: reconciliation review; indicative fee 8.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 29079m && amount < 531400m && dailyTotal >= 3976136m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-059: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 615156m && amount < 1161707m && dailyTotal >= 5115704m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-060: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 119251m && amount < 990094m && dailyTotal >= 1051143m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-061: reconciliation review; indicative fee 4.80 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 534086m && amount < 581509m && dailyTotal >= 6400161m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-062: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 273042m && amount < 808899m && dailyTotal >= 1941285m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-063: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 285741m && amount < 907247m && dailyTotal >= 7066766m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-064: settlement hold; indicative fee 9.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 304045m && amount < 681342m && dailyTotal >= 472620m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-065: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 443077m && amount < 1009575m && dailyTotal >= 2621112m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-066: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 104087m && amount < 772437m && dailyTotal >= 7415571m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-067: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 65772m && amount < 934739m && dailyTotal >= 7547852m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-068: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 333895m && amount < 505891m && dailyTotal >= 1097797m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-069: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 19636m && amount < 186602m && dailyTotal >= 5491949m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-070: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 864554m && amount < 1567001m && dailyTotal >= 6273654m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-071: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 211506m && amount < 945414m && dailyTotal >= 825644m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-072: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 696346m && amount < 1022075m && dailyTotal >= 7206141m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-073: additional verification; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 782176m && amount < 905139m && dailyTotal >= 4516914m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-074: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 178657m && amount < 649531m && dailyTotal >= 6243943m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-075: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 399463m && amount < 659130m && dailyTotal >= 4599633m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-076: fee exception; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 655502m && amount < 972627m && dailyTotal >= 2883847m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-077: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 295215m && amount < 390196m && dailyTotal >= 2272893m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-078: settlement hold; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 313303m && amount < 984793m && dailyTotal >= 8010338m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-079: reconciliation review; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 54474m && amount < 649971m && dailyTotal >= 1322529m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-080: additional verification; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 748257m && amount < 1544298m && dailyTotal >= 758857m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-081: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 158197m && amount < 486855m && dailyTotal >= 2691872m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-082: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 487232m && amount < 993815m && dailyTotal >= 7172622m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-083: reconciliation review; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 210788m && amount < 1047335m && dailyTotal >= 3756060m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-084: additional verification; indicative fee 5.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 112311m && amount < 754129m && dailyTotal >= 3891157m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-085: reconciliation review; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 492947m && amount < 719964m && dailyTotal >= 1992235m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-086: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 530040m && amount < 1000240m && dailyTotal >= 6015623m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-087: additional verification; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 352729m && amount < 407756m && dailyTotal >= 6710554m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-088: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 517829m && amount < 702172m && dailyTotal >= 5462300m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-089: additional verification; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 623762m && amount < 1204131m && dailyTotal >= 5951338m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00070-090: manual review; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 277892m && amount < 1154716m && dailyTotal >= 1338435m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-091: fee exception; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 405750m && amount < 661231m && dailyTotal >= 416399m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-092: settlement hold; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 518061m && amount < 872151m && dailyTotal >= 7521612m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-093: fee exception; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 126808m && amount < 637046m && dailyTotal >= 4489883m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00070-094: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 664959m && amount < 804611m && dailyTotal >= 500217m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00070-095: fee exception; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 237286m && amount < 1119133m && dailyTotal >= 6380234m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-096: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 730939m && amount < 1280689m && dailyTotal >= 2811253m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00070-097: settlement hold; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 322567m && amount < 1126171m && dailyTotal >= 66492m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-098: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 559944m && amount < 1318992m && dailyTotal >= 1012520m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00070-099: daily limit review; indicative fee 8.58 MYR");
            }
            return findings;
        }
    }
}
