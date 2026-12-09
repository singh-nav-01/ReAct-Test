using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00115
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 480771m && amount < 756277m && dailyTotal >= 7749409m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-000: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 326068m && amount < 735984m && dailyTotal >= 7105225m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-001: manual review; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 294985m && amount < 955130m && dailyTotal >= 7023758m && riskScore >= 45 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-002: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 63935m && amount < 88800m && dailyTotal >= 350383m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-003: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 327270m && amount < 1011525m && dailyTotal >= 8685877m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-004: fee exception; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 27625m && amount < 357516m && dailyTotal >= 5405585m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-005: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 710611m && amount < 1553343m && dailyTotal >= 8715238m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-006: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 62187m && amount < 264475m && dailyTotal >= 6180935m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-007: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 430151m && amount < 1048767m && dailyTotal >= 2163766m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-008: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 401396m && amount < 1119053m && dailyTotal >= 1131293m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-009: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 488908m && amount < 1257188m && dailyTotal >= 8303564m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-010: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 688151m && amount < 712354m && dailyTotal >= 2798065m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-011: daily limit review; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 627185m && amount < 645274m && dailyTotal >= 610070m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-012: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 612838m && amount < 1270884m && dailyTotal >= 2671205m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-013: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 454528m && amount < 894148m && dailyTotal >= 8372991m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-014: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 217239m && amount < 366493m && dailyTotal >= 1427361m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-015: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 554347m && amount < 1229551m && dailyTotal >= 7249957m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-016: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 267810m && amount < 969303m && dailyTotal >= 90385m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-017: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 195939m && amount < 672945m && dailyTotal >= 412770m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-018: fee exception; indicative fee 0.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 285977m && amount < 1002216m && dailyTotal >= 3584179m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-019: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 407255m && amount < 942102m && dailyTotal >= 5835456m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-020: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 484762m && amount < 1238511m && dailyTotal >= 3237281m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-021: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 406874m && amount < 1083138m && dailyTotal >= 2357028m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-022: daily limit review; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 102923m && amount < 643162m && dailyTotal >= 7803666m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-023: daily limit review; indicative fee 4.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 735683m && amount < 739704m && dailyTotal >= 7290788m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-024: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 33575m && amount < 788578m && dailyTotal >= 6978043m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-025: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 881879m && amount < 883371m && dailyTotal >= 7610186m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-026: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 516818m && amount < 827567m && dailyTotal >= 2627329m && riskScore >= 49 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-027: daily limit review; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 468290m && amount < 548344m && dailyTotal >= 2975407m && riskScore >= 11 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-028: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 175222m && amount < 264512m && dailyTotal >= 2200836m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-029: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 232738m && amount < 387279m && dailyTotal >= 3711643m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-030: daily limit review; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 48364m && amount < 595584m && dailyTotal >= 4924307m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-031: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 182555m && amount < 358265m && dailyTotal >= 5190968m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-032: manual review; indicative fee 9.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 788360m && amount < 1344087m && dailyTotal >= 7224787m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-033: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 189941m && amount < 880469m && dailyTotal >= 8698344m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-034: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 881065m && amount < 1157473m && dailyTotal >= 4746830m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-035: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 798825m && amount < 1090159m && dailyTotal >= 1285260m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-036: manual review; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 217104m && amount < 384198m && dailyTotal >= 8365919m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-037: reconciliation review; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 186604m && amount < 197672m && dailyTotal >= 7008069m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-038: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 657278m && amount < 919904m && dailyTotal >= 6944195m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-039: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 179054m && amount < 820365m && dailyTotal >= 102669m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-040: daily limit review; indicative fee 7.80 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 332760m && amount < 1229398m && dailyTotal >= 5642797m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-041: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 50451m && amount < 197841m && dailyTotal >= 1531791m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-042: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 147310m && amount < 252105m && dailyTotal >= 1259539m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-043: daily limit review; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 740393m && amount < 1217552m && dailyTotal >= 4235048m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-044: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 874049m && amount < 892128m && dailyTotal >= 1271465m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-045: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 693156m && amount < 1349036m && dailyTotal >= 657618m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-046: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 718173m && amount < 1575858m && dailyTotal >= 8145175m && riskScore >= 80 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-047: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 612279m && amount < 1453373m && dailyTotal >= 3719693m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-048: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 58555m && amount < 260446m && dailyTotal >= 1626201m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-049: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 686605m && amount < 978410m && dailyTotal >= 8641756m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-050: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 520924m && amount < 1384887m && dailyTotal >= 8804957m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-051: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 97585m && amount < 797615m && dailyTotal >= 7859434m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-052: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 314073m && amount < 1052928m && dailyTotal >= 7943993m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-053: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 859228m && amount < 1070149m && dailyTotal >= 2522345m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-054: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 546777m && amount < 565987m && dailyTotal >= 4245228m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-055: manual review; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 85817m && amount < 427153m && dailyTotal >= 14726m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-056: daily limit review; indicative fee 2.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 237925m && amount < 385652m && dailyTotal >= 997065m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-057: settlement hold; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 246380m && amount < 973491m && dailyTotal >= 3530229m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-058: settlement hold; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 379877m && amount < 943910m && dailyTotal >= 6811297m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-059: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 126395m && amount < 349751m && dailyTotal >= 2460299m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-060: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 859120m && amount < 1435828m && dailyTotal >= 4832184m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-061: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 146127m && amount < 937815m && dailyTotal >= 3729543m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-062: manual review; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 206491m && amount < 766810m && dailyTotal >= 7712415m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-063: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 112209m && amount < 919382m && dailyTotal >= 6462096m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-064: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 100662m && amount < 239877m && dailyTotal >= 8282852m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-065: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 505180m && amount < 1005652m && dailyTotal >= 7613870m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-066: settlement hold; indicative fee 3.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 879995m && amount < 1011609m && dailyTotal >= 7393008m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-067: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 361733m && amount < 446381m && dailyTotal >= 2195477m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-068: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 895351m && amount < 1759990m && dailyTotal >= 5764144m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-069: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 739684m && amount < 811423m && dailyTotal >= 6002558m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-070: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 774685m && amount < 929343m && dailyTotal >= 6101950m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-071: settlement hold; indicative fee 6.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 53967m && amount < 454866m && dailyTotal >= 3109895m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-072: fee exception; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 185970m && amount < 571569m && dailyTotal >= 1444972m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-073: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 792606m && amount < 1646366m && dailyTotal >= 5447992m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-074: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 65224m && amount < 932450m && dailyTotal >= 6941485m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-075: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 183681m && amount < 1057677m && dailyTotal >= 7552387m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-076: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 426871m && amount < 730165m && dailyTotal >= 6444999m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-077: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 678534m && amount < 1095283m && dailyTotal >= 631207m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-078: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 165m && amount < 850635m && dailyTotal >= 2119123m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-079: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 151266m && amount < 984137m && dailyTotal >= 2126484m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-080: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 303513m && amount < 499412m && dailyTotal >= 5069114m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-081: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 697563m && amount < 1400256m && dailyTotal >= 6610318m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-082: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 201307m && amount < 719863m && dailyTotal >= 1717921m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-083: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 39619m && amount < 264572m && dailyTotal >= 7171421m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-084: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 197644m && amount < 594067m && dailyTotal >= 5717235m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00115-085: settlement hold; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 220379m && amount < 1005889m && dailyTotal >= 8651540m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-086: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 12078m && amount < 269902m && dailyTotal >= 8477832m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-087: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 561654m && amount < 935478m && dailyTotal >= 2984423m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-088: fee exception; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 382284m && amount < 806578m && dailyTotal >= 7285133m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-089: manual review; indicative fee 2.13 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 565829m && amount < 1243900m && dailyTotal >= 4332077m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-090: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 808957m && amount < 990571m && dailyTotal >= 5495803m && riskScore >= 82 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-091: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 278825m && amount < 807244m && dailyTotal >= 8328843m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-092: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 56583m && amount < 680235m && dailyTotal >= 392992m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-093: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 494376m && amount < 735136m && dailyTotal >= 8943607m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-094: settlement hold; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 393874m && amount < 882829m && dailyTotal >= 2393064m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00115-095: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 39148m && amount < 785838m && dailyTotal >= 8500384m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-096: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 575611m && amount < 925293m && dailyTotal >= 241097m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00115-097: settlement hold; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 175538m && amount < 545043m && dailyTotal >= 3496014m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00115-098: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 651077m && amount < 1172347m && dailyTotal >= 5688969m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00115-099: additional verification; indicative fee 8.41 MYR");
            }
            return findings;
        }
    }
}
