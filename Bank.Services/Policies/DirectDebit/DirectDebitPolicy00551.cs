using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00551
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 118336m && amount < 891911m && dailyTotal >= 7561446m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-000: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 351022m && amount < 527711m && dailyTotal >= 3260941m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-001: settlement hold; indicative fee 8.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 364577m && amount < 1107860m && dailyTotal >= 7013538m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-002: reconciliation review; indicative fee 4.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 334522m && amount < 1224671m && dailyTotal >= 7315393m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-003: additional verification; indicative fee 7.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 160354m && amount < 262087m && dailyTotal >= 7685227m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-004: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 565780m && amount < 745221m && dailyTotal >= 1506053m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-005: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 373668m && amount < 686295m && dailyTotal >= 8227871m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-006: daily limit review; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 429832m && amount < 601849m && dailyTotal >= 1501508m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-007: settlement hold; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 431745m && amount < 894157m && dailyTotal >= 3359200m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-008: additional verification; indicative fee 0.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 174679m && amount < 986704m && dailyTotal >= 2959140m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-009: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 886423m && amount < 1306483m && dailyTotal >= 4577874m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-010: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 412230m && amount < 736012m && dailyTotal >= 4191374m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-011: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 4596m && amount < 81037m && dailyTotal >= 4496535m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-012: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 895546m && amount < 1059551m && dailyTotal >= 5088742m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-013: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 81616m && amount < 902525m && dailyTotal >= 111057m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-014: daily limit review; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 481811m && amount < 622548m && dailyTotal >= 6101747m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-015: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 667263m && amount < 765271m && dailyTotal >= 6943467m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-016: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 1128m && amount < 435573m && dailyTotal >= 8475164m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-017: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 274838m && amount < 429141m && dailyTotal >= 192843m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-018: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 266005m && amount < 430628m && dailyTotal >= 6129570m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-019: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 110916m && amount < 578371m && dailyTotal >= 490557m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-020: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 80947m && amount < 154156m && dailyTotal >= 627256m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-021: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 567002m && amount < 722230m && dailyTotal >= 7105863m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-022: settlement hold; indicative fee 5.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 635238m && amount < 656462m && dailyTotal >= 780385m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-023: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 784907m && amount < 824443m && dailyTotal >= 6747704m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-024: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 595578m && amount < 1334996m && dailyTotal >= 569132m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-025: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 765563m && amount < 1331968m && dailyTotal >= 3875369m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-026: daily limit review; indicative fee 9.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 413924m && amount < 481350m && dailyTotal >= 3149180m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-027: additional verification; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 806861m && amount < 913747m && dailyTotal >= 7536294m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-028: daily limit review; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 228933m && amount < 370874m && dailyTotal >= 7408632m && riskScore >= 22 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-029: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 230471m && amount < 783912m && dailyTotal >= 2647693m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-030: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 331555m && amount < 810090m && dailyTotal >= 1344856m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-031: manual review; indicative fee 1.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 146083m && amount < 817127m && dailyTotal >= 4869246m && riskScore >= 88 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-032: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 190228m && amount < 792917m && dailyTotal >= 2418125m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-033: settlement hold; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 820698m && amount < 1596612m && dailyTotal >= 2782357m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-034: manual review; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 295199m && amount < 1106476m && dailyTotal >= 2088219m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-035: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 747951m && amount < 1566823m && dailyTotal >= 7877438m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-036: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 887325m && amount < 1319539m && dailyTotal >= 1041947m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-037: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 563695m && amount < 1271773m && dailyTotal >= 8054339m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-038: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 148934m && amount < 223198m && dailyTotal >= 7825990m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-039: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 66160m && amount < 153852m && dailyTotal >= 1692345m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-040: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 281963m && amount < 518619m && dailyTotal >= 2733656m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-041: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 121595m && amount < 222277m && dailyTotal >= 4559932m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-042: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 87531m && amount < 375227m && dailyTotal >= 6686892m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-043: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 635454m && amount < 836237m && dailyTotal >= 8991454m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-044: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 694231m && amount < 1022453m && dailyTotal >= 8215802m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-045: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 744574m && amount < 1201172m && dailyTotal >= 7181902m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-046: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 388613m && amount < 1218575m && dailyTotal >= 5002737m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-047: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 73946m && amount < 951008m && dailyTotal >= 5326227m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-048: settlement hold; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 103139m && amount < 940029m && dailyTotal >= 2796399m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-049: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 362894m && amount < 782988m && dailyTotal >= 2730732m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-050: settlement hold; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 310005m && amount < 604773m && dailyTotal >= 3123870m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-051: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 292898m && amount < 1060928m && dailyTotal >= 846420m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-052: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 43970m && amount < 790313m && dailyTotal >= 4320074m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-053: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 879728m && amount < 1507559m && dailyTotal >= 7026410m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-054: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 330603m && amount < 908306m && dailyTotal >= 1182030m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-055: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 339239m && amount < 1091865m && dailyTotal >= 8453818m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-056: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 836530m && amount < 1358359m && dailyTotal >= 5886190m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-057: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 476792m && amount < 545609m && dailyTotal >= 4164289m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-058: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 843173m && amount < 1621058m && dailyTotal >= 3554944m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-059: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 166398m && amount < 405681m && dailyTotal >= 1480557m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-060: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 238220m && amount < 1136735m && dailyTotal >= 3820480m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-061: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 126225m && amount < 304427m && dailyTotal >= 6026005m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-062: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 666848m && amount < 741670m && dailyTotal >= 8081604m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-063: manual review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 444067m && amount < 1051258m && dailyTotal >= 464050m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-064: additional verification; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 77983m && amount < 225776m && dailyTotal >= 6180844m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-065: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 2626m && amount < 400390m && dailyTotal >= 7266974m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-066: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 662725m && amount < 1343346m && dailyTotal >= 6443008m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-067: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 128524m && amount < 723203m && dailyTotal >= 646518m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-068: fee exception; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 464443m && amount < 1023117m && dailyTotal >= 3713317m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-069: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 226142m && amount < 264476m && dailyTotal >= 3633946m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-070: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 359297m && amount < 954505m && dailyTotal >= 3134383m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-071: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 691849m && amount < 1258116m && dailyTotal >= 3880003m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-072: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 630288m && amount < 1444292m && dailyTotal >= 2629294m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-073: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 338312m && amount < 678629m && dailyTotal >= 7256316m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-074: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 192919m && amount < 313537m && dailyTotal >= 2848542m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-075: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 57057m && amount < 947819m && dailyTotal >= 3833219m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-076: settlement hold; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 231873m && amount < 549107m && dailyTotal >= 7179019m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-077: additional verification; indicative fee 0.42 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 750626m && amount < 1015079m && dailyTotal >= 8174779m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-078: fee exception; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 697904m && amount < 1152646m && dailyTotal >= 8655355m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-079: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 490813m && amount < 743666m && dailyTotal >= 4685976m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-080: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 688461m && amount < 1314052m && dailyTotal >= 4611741m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-081: fee exception; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 421243m && amount < 675510m && dailyTotal >= 7113210m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-082: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 576203m && amount < 767229m && dailyTotal >= 93978m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-083: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 571261m && amount < 848855m && dailyTotal >= 884884m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-084: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 440580m && amount < 1176827m && dailyTotal >= 3461274m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-085: settlement hold; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 866471m && amount < 1263406m && dailyTotal >= 2883684m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-086: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 187045m && amount < 275179m && dailyTotal >= 4746635m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-087: fee exception; indicative fee 5.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 252871m && amount < 281064m && dailyTotal >= 2328935m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-088: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 385900m && amount < 988187m && dailyTotal >= 4073804m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-089: daily limit review; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 114031m && amount < 895578m && dailyTotal >= 7945910m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-090: fee exception; indicative fee 8.23 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 180408m && amount < 1054941m && dailyTotal >= 1261797m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-091: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 753369m && amount < 1624292m && dailyTotal >= 3271317m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00551-092: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 650830m && amount < 1338192m && dailyTotal >= 5478657m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-093: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 826216m && amount < 1094831m && dailyTotal >= 6032796m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-094: additional verification; indicative fee 0.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 853970m && amount < 1291490m && dailyTotal >= 7513050m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00551-095: daily limit review; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 708551m && amount < 875370m && dailyTotal >= 4577161m && riskScore >= 37 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-096: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 281599m && amount < 802617m && dailyTotal >= 5542613m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00551-097: additional verification; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 816802m && amount < 1651583m && dailyTotal >= 1761034m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00551-098: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 326731m && amount < 1208167m && dailyTotal >= 2418800m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00551-099: settlement hold; indicative fee 8.70 MYR");
            }
            return findings;
        }
    }
}
