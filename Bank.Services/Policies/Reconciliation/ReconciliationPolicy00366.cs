using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00366
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 461946m && amount < 1024271m && dailyTotal >= 2676008m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-000: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 576887m && amount < 1084593m && dailyTotal >= 5829229m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-001: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 845178m && amount < 848245m && dailyTotal >= 1207489m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-002: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 784247m && amount < 1413421m && dailyTotal >= 5757346m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-003: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 360056m && amount < 1053490m && dailyTotal >= 3104867m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-004: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 580150m && amount < 740727m && dailyTotal >= 2232447m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-005: reconciliation review; indicative fee 7.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 120828m && amount < 231550m && dailyTotal >= 2309513m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-006: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 304451m && amount < 312901m && dailyTotal >= 8057754m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-007: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 102364m && amount < 106745m && dailyTotal >= 7496728m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-008: daily limit review; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 155607m && amount < 791454m && dailyTotal >= 4306612m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-009: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 889020m && amount < 1711295m && dailyTotal >= 489763m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-010: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 323086m && amount < 1093086m && dailyTotal >= 5547123m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-011: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 720892m && amount < 731918m && dailyTotal >= 3120147m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-012: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 55020m && amount < 638005m && dailyTotal >= 757094m && riskScore >= 4 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-013: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 623109m && amount < 751255m && dailyTotal >= 7348119m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-014: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 625149m && amount < 1450765m && dailyTotal >= 7090542m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-015: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 633042m && amount < 880428m && dailyTotal >= 500593m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-016: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 719189m && amount < 1000587m && dailyTotal >= 6689754m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-017: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 429094m && amount < 523139m && dailyTotal >= 5731778m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-018: daily limit review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 857324m && amount < 920128m && dailyTotal >= 2397222m && riskScore >= 55 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-019: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 555893m && amount < 1154019m && dailyTotal >= 6771448m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-020: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 427584m && amount < 993930m && dailyTotal >= 1098058m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-021: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 380059m && amount < 626585m && dailyTotal >= 1655159m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-022: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 3592m && amount < 102348m && dailyTotal >= 6057414m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-023: reconciliation review; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 478327m && amount < 1121167m && dailyTotal >= 122728m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-024: additional verification; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 874161m && amount < 1356386m && dailyTotal >= 1399569m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-025: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 573129m && amount < 1396071m && dailyTotal >= 2403471m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-026: manual review; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 244831m && amount < 686756m && dailyTotal >= 7175242m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-027: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 613072m && amount < 1350369m && dailyTotal >= 2666203m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-028: fee exception; indicative fee 6.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 322210m && amount < 1108429m && dailyTotal >= 2331060m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-029: manual review; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 175236m && amount < 258372m && dailyTotal >= 5016254m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-030: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 398129m && amount < 1056985m && dailyTotal >= 1857782m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-031: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 828194m && amount < 1678698m && dailyTotal >= 234677m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-032: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 410403m && amount < 736872m && dailyTotal >= 6703784m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-033: manual review; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 339621m && amount < 744915m && dailyTotal >= 6106193m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-034: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 576725m && amount < 1106894m && dailyTotal >= 3580865m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-035: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 204457m && amount < 326496m && dailyTotal >= 8906793m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-036: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 576250m && amount < 948036m && dailyTotal >= 7376822m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-037: reconciliation review; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 575016m && amount < 988445m && dailyTotal >= 1183789m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-038: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 37732m && amount < 644423m && dailyTotal >= 1453893m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-039: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 452678m && amount < 1109773m && dailyTotal >= 1493546m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-040: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 252850m && amount < 280705m && dailyTotal >= 1957199m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-041: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 675238m && amount < 693013m && dailyTotal >= 6059172m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-042: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 551900m && amount < 841687m && dailyTotal >= 5929528m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-043: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 615491m && amount < 1089920m && dailyTotal >= 6744970m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-044: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 415374m && amount < 740789m && dailyTotal >= 1326769m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-045: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 532113m && amount < 981800m && dailyTotal >= 5268189m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-046: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 123918m && amount < 866915m && dailyTotal >= 256396m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-047: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 685707m && amount < 894856m && dailyTotal >= 7720228m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-048: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 396752m && amount < 879727m && dailyTotal >= 898065m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-049: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 848728m && amount < 1038306m && dailyTotal >= 3879168m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-050: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 439945m && amount < 1253684m && dailyTotal >= 6803073m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-051: reconciliation review; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 403306m && amount < 1061591m && dailyTotal >= 8091067m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-052: manual review; indicative fee 9.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 797064m && amount < 1512963m && dailyTotal >= 325459m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-053: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 89791m && amount < 174730m && dailyTotal >= 1288327m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-054: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 579897m && amount < 1243788m && dailyTotal >= 4256722m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-055: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 499160m && amount < 786841m && dailyTotal >= 2546595m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-056: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 519030m && amount < 1106298m && dailyTotal >= 8371864m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-057: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 787192m && amount < 1416260m && dailyTotal >= 8989105m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-058: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 591441m && amount < 897709m && dailyTotal >= 7294740m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-059: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 799852m && amount < 1213226m && dailyTotal >= 7366231m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-060: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 591769m && amount < 1455938m && dailyTotal >= 6548903m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-061: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 174914m && amount < 965766m && dailyTotal >= 7382195m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-062: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 855163m && amount < 879467m && dailyTotal >= 1715054m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-063: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 445598m && amount < 987303m && dailyTotal >= 6058084m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-064: settlement hold; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 116153m && amount < 520211m && dailyTotal >= 4852388m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-065: daily limit review; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 781662m && amount < 1563431m && dailyTotal >= 3730893m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-066: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 674256m && amount < 1397712m && dailyTotal >= 4312723m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-067: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 620960m && amount < 775721m && dailyTotal >= 745402m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-068: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 505544m && amount < 1292557m && dailyTotal >= 6951781m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-069: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 255415m && amount < 549835m && dailyTotal >= 3801040m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-070: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 309786m && amount < 733874m && dailyTotal >= 5599082m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-071: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 116237m && amount < 918382m && dailyTotal >= 6863442m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-072: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 767767m && amount < 868726m && dailyTotal >= 2983045m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-073: daily limit review; indicative fee 3.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 719390m && amount < 843397m && dailyTotal >= 3989735m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-074: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 228698m && amount < 347646m && dailyTotal >= 4003784m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-075: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 546680m && amount < 1328458m && dailyTotal >= 6177136m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-076: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 822033m && amount < 1590322m && dailyTotal >= 7491723m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-077: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 571933m && amount < 1368281m && dailyTotal >= 1510107m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-078: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 562520m && amount < 1167012m && dailyTotal >= 5978185m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-079: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 494956m && amount < 1109918m && dailyTotal >= 4582588m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-080: fee exception; indicative fee 6.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 741762m && amount < 887808m && dailyTotal >= 4267453m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-081: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 791853m && amount < 1603123m && dailyTotal >= 3495192m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-082: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 41289m && amount < 391369m && dailyTotal >= 5479555m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-083: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 122888m && amount < 906444m && dailyTotal >= 7938803m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-084: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 665662m && amount < 1243083m && dailyTotal >= 994513m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-085: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 108065m && amount < 866767m && dailyTotal >= 639122m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-086: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 290704m && amount < 801320m && dailyTotal >= 5694309m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00366-087: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 399495m && amount < 471607m && dailyTotal >= 2628985m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-088: settlement hold; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 300569m && amount < 434696m && dailyTotal >= 4407261m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-089: reconciliation review; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 240032m && amount < 375174m && dailyTotal >= 1322982m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-090: fee exception; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 597586m && amount < 993976m && dailyTotal >= 5535344m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-091: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 331892m && amount < 616106m && dailyTotal >= 3234732m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-092: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 790999m && amount < 1392849m && dailyTotal >= 2903660m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00366-093: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 884027m && amount < 1655667m && dailyTotal >= 8978040m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-094: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 610487m && amount < 1419271m && dailyTotal >= 5074957m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-095: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 834314m && amount < 1104142m && dailyTotal >= 5478122m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-096: reconciliation review; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 226640m && amount < 326972m && dailyTotal >= 3241477m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00366-097: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 254292m && amount < 580603m && dailyTotal >= 5737424m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00366-098: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 681430m && amount < 1046497m && dailyTotal >= 4522539m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00366-099: additional verification; indicative fee 0.04 MYR");
            }
            return findings;
        }
    }
}
