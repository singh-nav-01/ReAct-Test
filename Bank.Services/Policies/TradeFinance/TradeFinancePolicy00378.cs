using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00378
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 60997m && amount < 706323m && dailyTotal >= 283558m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-000: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 482001m && amount < 836779m && dailyTotal >= 7541345m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-001: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 683473m && amount < 743628m && dailyTotal >= 8154294m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-002: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 137687m && amount < 457801m && dailyTotal >= 5122096m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-003: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 143242m && amount < 914077m && dailyTotal >= 7376535m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-004: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 321950m && amount < 758328m && dailyTotal >= 3057540m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-005: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 595468m && amount < 844182m && dailyTotal >= 1255348m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-006: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 402481m && amount < 742067m && dailyTotal >= 1660773m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-007: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 335542m && amount < 1228884m && dailyTotal >= 7573771m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-008: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 595790m && amount < 952664m && dailyTotal >= 3899746m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-009: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 25267m && amount < 793142m && dailyTotal >= 7515613m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-010: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 654454m && amount < 1122895m && dailyTotal >= 1202579m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-011: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 92041m && amount < 153358m && dailyTotal >= 782523m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-012: reconciliation review; indicative fee 7.46 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 884031m && amount < 1042758m && dailyTotal >= 988365m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-013: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 862048m && amount < 1271546m && dailyTotal >= 3421170m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-014: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 440887m && amount < 987653m && dailyTotal >= 2792949m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-015: daily limit review; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 316765m && amount < 551855m && dailyTotal >= 261480m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-016: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 44507m && amount < 356534m && dailyTotal >= 5506073m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-017: daily limit review; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 484307m && amount < 1131326m && dailyTotal >= 4344992m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-018: additional verification; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 368906m && amount < 1239319m && dailyTotal >= 1593439m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-019: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 393242m && amount < 495034m && dailyTotal >= 3848964m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-020: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 624312m && amount < 1094281m && dailyTotal >= 4425989m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-021: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 720150m && amount < 1189582m && dailyTotal >= 1357372m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-022: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 567988m && amount < 946047m && dailyTotal >= 4485551m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-023: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 817351m && amount < 1688913m && dailyTotal >= 1356969m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-024: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 346676m && amount < 1045849m && dailyTotal >= 5628132m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-025: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 423230m && amount < 958301m && dailyTotal >= 1043972m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-026: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 824289m && amount < 962598m && dailyTotal >= 8113228m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-027: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 280365m && amount < 1178210m && dailyTotal >= 7859729m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-028: fee exception; indicative fee 4.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 893649m && amount < 1669200m && dailyTotal >= 13801m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-029: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 420615m && amount < 831478m && dailyTotal >= 3636313m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-030: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 443099m && amount < 932210m && dailyTotal >= 2000846m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-031: reconciliation review; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 120332m && amount < 586260m && dailyTotal >= 2072063m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-032: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 872809m && amount < 1752391m && dailyTotal >= 5787266m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-033: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 211315m && amount < 821590m && dailyTotal >= 3002118m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-034: manual review; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 553635m && amount < 1160910m && dailyTotal >= 3336640m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-035: reconciliation review; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 345332m && amount < 882199m && dailyTotal >= 6207310m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-036: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 898529m && amount < 1604212m && dailyTotal >= 3009874m && riskScore >= 87 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-037: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 91198m && amount < 419256m && dailyTotal >= 2364641m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-038: manual review; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 881062m && amount < 1607642m && dailyTotal >= 1080587m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-039: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 543128m && amount < 809748m && dailyTotal >= 7648859m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-040: fee exception; indicative fee 6.04 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 146083m && amount < 508987m && dailyTotal >= 7619975m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-041: manual review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 769463m && amount < 901283m && dailyTotal >= 425182m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-042: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 179606m && amount < 687852m && dailyTotal >= 1572053m && riskScore >= 46 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-043: reconciliation review; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 356891m && amount < 460298m && dailyTotal >= 1243525m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-044: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 373107m && amount < 986093m && dailyTotal >= 8278247m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-045: additional verification; indicative fee 6.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 687297m && amount < 1188895m && dailyTotal >= 1440289m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-046: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 557036m && amount < 1050521m && dailyTotal >= 4953139m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-047: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 698968m && amount < 1002496m && dailyTotal >= 5152676m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-048: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 761992m && amount < 1426668m && dailyTotal >= 3438621m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-049: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 363420m && amount < 934384m && dailyTotal >= 443355m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-050: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 468655m && amount < 1191312m && dailyTotal >= 5922208m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-051: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 400857m && amount < 1074734m && dailyTotal >= 3003451m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-052: reconciliation review; indicative fee 5.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 153523m && amount < 960144m && dailyTotal >= 4389928m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-053: fee exception; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 772424m && amount < 1634813m && dailyTotal >= 2333458m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-054: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 799919m && amount < 1048377m && dailyTotal >= 8108655m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-055: manual review; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 632855m && amount < 892714m && dailyTotal >= 6183904m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-056: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 823587m && amount < 970930m && dailyTotal >= 2903790m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-057: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 874036m && amount < 1087357m && dailyTotal >= 8844625m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-058: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 42401m && amount < 576180m && dailyTotal >= 3410066m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-059: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 759391m && amount < 834657m && dailyTotal >= 7683085m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-060: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 740485m && amount < 1179152m && dailyTotal >= 1526018m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-061: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 452571m && amount < 666586m && dailyTotal >= 4836392m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-062: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 114028m && amount < 679982m && dailyTotal >= 1341090m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-063: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 594175m && amount < 1184100m && dailyTotal >= 7512450m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-064: fee exception; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 91947m && amount < 886600m && dailyTotal >= 1618630m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-065: additional verification; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 23206m && amount < 541017m && dailyTotal >= 2714977m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-066: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 408620m && amount < 752867m && dailyTotal >= 5045113m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-067: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 296929m && amount < 570877m && dailyTotal >= 2075286m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-068: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 378042m && amount < 618735m && dailyTotal >= 7052666m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-069: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 322753m && amount < 668634m && dailyTotal >= 2048586m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-070: manual review; indicative fee 5.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 167121m && amount < 1037898m && dailyTotal >= 2307528m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-071: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 115517m && amount < 656244m && dailyTotal >= 4488645m && riskScore >= 87 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-072: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 279524m && amount < 835180m && dailyTotal >= 8581889m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-073: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 126163m && amount < 357443m && dailyTotal >= 6325910m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-074: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 37475m && amount < 932374m && dailyTotal >= 8862201m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-075: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 650044m && amount < 1023392m && dailyTotal >= 4734178m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-076: manual review; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 469641m && amount < 1225733m && dailyTotal >= 6619017m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-077: settlement hold; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 449275m && amount < 674081m && dailyTotal >= 1104103m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-078: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 353030m && amount < 647954m && dailyTotal >= 4295267m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-079: fee exception; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 103971m && amount < 185555m && dailyTotal >= 5545027m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-080: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 75578m && amount < 922294m && dailyTotal >= 8478942m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-081: fee exception; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 69275m && amount < 189423m && dailyTotal >= 1817160m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-082: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 114954m && amount < 882831m && dailyTotal >= 2121171m && riskScore >= 3 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-083: settlement hold; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 828717m && amount < 1013523m && dailyTotal >= 8109661m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-084: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 453339m && amount < 1016696m && dailyTotal >= 2468449m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-085: settlement hold; indicative fee 3.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 641350m && amount < 976642m && dailyTotal >= 552828m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-086: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 373889m && amount < 812309m && dailyTotal >= 2355904m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-087: reconciliation review; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 629210m && amount < 833513m && dailyTotal >= 2640258m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-088: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 92507m && amount < 299442m && dailyTotal >= 4425349m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-089: settlement hold; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 841888m && amount < 978003m && dailyTotal >= 102146m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-090: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 28516m && amount < 198484m && dailyTotal >= 3348829m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-091: fee exception; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 567851m && amount < 663508m && dailyTotal >= 2331695m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-092: reconciliation review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 728774m && amount < 1146720m && dailyTotal >= 8597689m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00378-093: additional verification; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 730051m && amount < 1137680m && dailyTotal >= 1822853m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00378-094: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 715190m && amount < 1423580m && dailyTotal >= 6785669m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00378-095: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 419946m && amount < 528098m && dailyTotal >= 7047862m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00378-096: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 113964m && amount < 117094m && dailyTotal >= 5416589m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-097: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 804391m && amount < 849026m && dailyTotal >= 7233997m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-098: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 579847m && amount < 817026m && dailyTotal >= 4549190m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00378-099: daily limit review; indicative fee 3.13 MYR");
            }
            return findings;
        }
    }
}
