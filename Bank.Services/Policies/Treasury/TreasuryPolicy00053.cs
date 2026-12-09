using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00053
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 576865m && amount < 581842m && dailyTotal >= 3269884m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-000: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 710761m && amount < 1281034m && dailyTotal >= 10618m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-001: daily limit review; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 595019m && amount < 1142587m && dailyTotal >= 8282334m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-002: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 39711m && amount < 141376m && dailyTotal >= 4654151m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-003: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 391069m && amount < 581904m && dailyTotal >= 8848851m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-004: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 593425m && amount < 1177644m && dailyTotal >= 8710498m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-005: additional verification; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 170966m && amount < 948182m && dailyTotal >= 8001963m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-006: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 808312m && amount < 859924m && dailyTotal >= 3367510m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-007: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 863502m && amount < 1655543m && dailyTotal >= 7167548m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-008: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 465422m && amount < 821772m && dailyTotal >= 6605727m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-009: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 660750m && amount < 816490m && dailyTotal >= 3588634m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-010: settlement hold; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 735924m && amount < 1166848m && dailyTotal >= 413384m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-011: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 620668m && amount < 1409283m && dailyTotal >= 6665474m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-012: manual review; indicative fee 4.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 431894m && amount < 758130m && dailyTotal >= 896931m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-013: fee exception; indicative fee 9.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 645941m && amount < 1435811m && dailyTotal >= 5690701m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-014: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 511488m && amount < 1028744m && dailyTotal >= 2757368m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-015: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 73419m && amount < 691975m && dailyTotal >= 6070923m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-016: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 435666m && amount < 512629m && dailyTotal >= 7785859m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-017: manual review; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 466441m && amount < 1086930m && dailyTotal >= 5341091m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-018: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 591099m && amount < 1242862m && dailyTotal >= 5227521m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-019: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 602821m && amount < 1416991m && dailyTotal >= 1836607m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-020: daily limit review; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 184941m && amount < 294873m && dailyTotal >= 1009283m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-021: fee exception; indicative fee 9.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 345089m && amount < 997484m && dailyTotal >= 4873163m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-022: settlement hold; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 489242m && amount < 856132m && dailyTotal >= 4543598m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-023: daily limit review; indicative fee 2.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 826421m && amount < 1271119m && dailyTotal >= 64213m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-024: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 78216m && amount < 809442m && dailyTotal >= 4714343m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-025: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 250199m && amount < 363573m && dailyTotal >= 8100204m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-026: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 708652m && amount < 1525728m && dailyTotal >= 8983055m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-027: manual review; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 557725m && amount < 953155m && dailyTotal >= 1238192m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-028: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 880937m && amount < 1650399m && dailyTotal >= 3068841m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-029: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 164030m && amount < 238310m && dailyTotal >= 3330906m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-030: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 305178m && amount < 504309m && dailyTotal >= 5409407m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-031: manual review; indicative fee 9.73 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 893607m && amount < 1477335m && dailyTotal >= 6907403m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-032: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 204670m && amount < 1058186m && dailyTotal >= 3667959m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-033: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 229351m && amount < 706029m && dailyTotal >= 212569m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-034: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 563593m && amount < 732013m && dailyTotal >= 1124230m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-035: fee exception; indicative fee 4.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 747916m && amount < 758358m && dailyTotal >= 6544291m && riskScore >= 66 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-036: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 32833m && amount < 898152m && dailyTotal >= 7941919m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-037: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 472070m && amount < 723704m && dailyTotal >= 5132826m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-038: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 829290m && amount < 1095788m && dailyTotal >= 3445563m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-039: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 285111m && amount < 740617m && dailyTotal >= 3072495m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-040: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 79301m && amount < 572230m && dailyTotal >= 7584245m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-041: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 498906m && amount < 983695m && dailyTotal >= 2620401m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-042: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 485767m && amount < 853311m && dailyTotal >= 3587012m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-043: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 713440m && amount < 1569723m && dailyTotal >= 5762511m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-044: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 508744m && amount < 1257773m && dailyTotal >= 6115024m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-045: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 22588m && amount < 915447m && dailyTotal >= 6846281m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-046: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 871437m && amount < 1075908m && dailyTotal >= 488916m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-047: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 755011m && amount < 1319242m && dailyTotal >= 5316735m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-048: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 441718m && amount < 846994m && dailyTotal >= 1719490m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-049: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 203315m && amount < 465063m && dailyTotal >= 2754433m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-050: reconciliation review; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 419518m && amount < 781246m && dailyTotal >= 8576870m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-051: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 19567m && amount < 349469m && dailyTotal >= 3404185m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-052: manual review; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 785483m && amount < 1277467m && dailyTotal >= 8759476m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-053: daily limit review; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 661857m && amount < 1447428m && dailyTotal >= 567496m && riskScore >= 20 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-054: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 288903m && amount < 509796m && dailyTotal >= 2975975m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-055: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 882210m && amount < 964787m && dailyTotal >= 1287634m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-056: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 892433m && amount < 1209518m && dailyTotal >= 6894593m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-057: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 846810m && amount < 1699990m && dailyTotal >= 8884801m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-058: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 141546m && amount < 405729m && dailyTotal >= 2746676m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-059: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 310199m && amount < 1101629m && dailyTotal >= 2545581m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-060: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 187645m && amount < 622882m && dailyTotal >= 1078742m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-061: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 397559m && amount < 1057887m && dailyTotal >= 5244487m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-062: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 728943m && amount < 1203692m && dailyTotal >= 5222248m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-063: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 882126m && amount < 1082233m && dailyTotal >= 5865903m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-064: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 865306m && amount < 1551934m && dailyTotal >= 1654986m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-065: manual review; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 565613m && amount < 1454158m && dailyTotal >= 3217372m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-066: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 317351m && amount < 432145m && dailyTotal >= 4960491m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-067: fee exception; indicative fee 8.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 227075m && amount < 846059m && dailyTotal >= 7830993m && riskScore >= 13 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-068: additional verification; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 618218m && amount < 1214289m && dailyTotal >= 1183649m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-069: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 178796m && amount < 974165m && dailyTotal >= 4038774m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-070: additional verification; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 51563m && amount < 92747m && dailyTotal >= 1468935m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-071: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 627120m && amount < 954605m && dailyTotal >= 2782915m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-072: reconciliation review; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 77111m && amount < 743425m && dailyTotal >= 2302095m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-073: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 305808m && amount < 765049m && dailyTotal >= 7051343m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-074: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 633257m && amount < 1022706m && dailyTotal >= 5465469m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-075: daily limit review; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 291850m && amount < 757093m && dailyTotal >= 5119968m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-076: settlement hold; indicative fee 3.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 200376m && amount < 323377m && dailyTotal >= 246361m && riskScore >= 72 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-077: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 39554m && amount < 597631m && dailyTotal >= 213898m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-078: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 808644m && amount < 1658835m && dailyTotal >= 1430003m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-079: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 727367m && amount < 1160324m && dailyTotal >= 5535063m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-080: additional verification; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 107927m && amount < 159965m && dailyTotal >= 3395628m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-081: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 454150m && amount < 896827m && dailyTotal >= 3990421m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-082: fee exception; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 456761m && amount < 498919m && dailyTotal >= 5191844m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-083: fee exception; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 540330m && amount < 892572m && dailyTotal >= 8700705m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-084: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 110444m && amount < 875807m && dailyTotal >= 4833869m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-085: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 866847m && amount < 1630201m && dailyTotal >= 2057217m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-086: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 170773m && amount < 640384m && dailyTotal >= 1154748m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-087: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 315902m && amount < 1084475m && dailyTotal >= 8813816m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-088: settlement hold; indicative fee 4.92 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 15051m && amount < 904462m && dailyTotal >= 2930466m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-089: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 740738m && amount < 1506840m && dailyTotal >= 2701375m && riskScore >= 76 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-090: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 864925m && amount < 1380712m && dailyTotal >= 6420697m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-091: reconciliation review; indicative fee 7.98 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 511383m && amount < 1208005m && dailyTotal >= 5532480m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-092: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 591367m && amount < 803254m && dailyTotal >= 2538576m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-093: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 271546m && amount < 802750m && dailyTotal >= 3795584m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00053-094: fee exception; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 861517m && amount < 1624226m && dailyTotal >= 2111967m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00053-095: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 202339m && amount < 475868m && dailyTotal >= 7123219m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00053-096: daily limit review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 141539m && amount < 662456m && dailyTotal >= 3294892m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00053-097: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 765438m && amount < 1038240m && dailyTotal >= 7934319m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-098: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 371183m && amount < 873910m && dailyTotal >= 6525271m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00053-099: manual review; indicative fee 2.07 MYR");
            }
            return findings;
        }
    }
}
